using System.Text.Json;
using NATS.Client.JetStream;
using Dws.Core.Models;
using Dws.Core.Services;
using Dws.Vision.Services;
using Dws.Core.Interfaces;

namespace Dws.Vision.Services;

public class VisionNatsConsumer : BackgroundService
{
    private readonly NatsJetStreamService _natsService;
    private readonly ICameraService _camera;
    private readonly S3StorageService _s3;
    private readonly INatsPublisher _publisher;
    private readonly ILogger<VisionNatsConsumer> _logger;
    private readonly IConfiguration _config;

    public VisionNatsConsumer(
        NatsJetStreamService natsService,
        ICameraService camera,
        S3StorageService s3,
        INatsPublisher publisher,
        ILogger<VisionNatsConsumer> logger,
        IConfiguration config)
    {
        _natsService = natsService;
        _camera = camera;
        _s3 = s3;
        _publisher = publisher;
        _logger = logger;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait for NATS to be ready
        await _natsService.InitializeAsync();

        var streamName = _config.GetValue<string>("JetStream:StreamName") ?? "DWS_STREAM";
        var consumerName = "vision-consumer";
        var subject = "shipment.arrived";

        _logger.LogInformation("Vision Consumer started on {Subject}", subject);

        try
        {
            // Consumer logic
            var consumer = await _natsService.JetStream.GetConsumerAsync(streamName, consumerName, stoppingToken);

            await foreach (var msg in consumer.ConsumeAsync<byte[]>(cancellationToken: stoppingToken))
            {
                try
                {
                    var json = System.Text.Encoding.UTF8.GetString(msg.Data);
                    var scan = JsonSerializer.Deserialize<DwsScan>(json);

                    if (scan != null)
                    {
                        _logger.LogInformation("Processing shipment.arrived for ScanId: {ScanId}", scan.ScanId);

                        // 1. Capture Image
                        var imageData = await _camera.CaptureImageAsync(scan.ScanId.ToString());

                        // 2. Upload to S3
                        var imageUrl = await _s3.UploadImageAsync(scan.ScanId.ToString(), imageData);

                        // 3. Update Scan Info
                        scan.ImagePath = imageUrl;
                        scan.ImageStatus = "Captured";

                        // 4. Publish shipment.captured
                        await _publisher.PublishAsync("shipment.captured", scan);
                        
                        _logger.LogInformation("Published shipment.captured for ScanId: {ScanId}", scan.ScanId);
                    }

                    await msg.AckAsync(cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing vision event");
                    await msg.NakAsync(cancellationToken: stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error in Vision Consumer");
        }
    }
}
