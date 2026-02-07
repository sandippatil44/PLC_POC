using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using System.Text.Json;
namespace Dws.Api.BackgroundTasks;

using Dws.Core.Services;

/// <summary>
/// Background service that consumes messages from NATS JetStream
/// </summary>
public class NatsConsumerService : BackgroundService
{
    private readonly NatsJetStreamService _natsService;
    private readonly ILogger<NatsConsumerService> _logger;
    private readonly IConfiguration _config;
    private readonly DwsRepository _repo;

    public NatsConsumerService(
        NatsJetStreamService natsService, 
        ILogger<NatsConsumerService> logger,
        IConfiguration config,
        DwsRepository repo)
    {
        _natsService = natsService;
        _logger = logger;
        _config = config;
        _repo = repo;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Wait a bit for the stream to be initialized
        await Task.Delay(2000, stoppingToken);

        var streamName = _config.GetValue<string>("JetStream:StreamName") ?? "DWS_STREAM";
        var consumerName = _config.GetValue<string>("JetStream:ConsumerName") ?? "dws-consumer";

        _logger.LogInformation("Starting NATS JetStream consumer for stream '{Stream}', consumer '{Consumer}'", 
            streamName, consumerName);

        try
        {
            var consumer = await _natsService.JetStream.GetConsumerAsync(streamName, consumerName, stoppingToken);

            await foreach (var msg in consumer.ConsumeAsync<byte[]>(cancellationToken: stoppingToken))
            {
                try
                {
                    var json = System.Text.Encoding.UTF8.GetString(msg.Data ?? Array.Empty<byte>());
                    DwsScan? scan = null;
                    
                    try
                    {
                        scan = JsonSerializer.Deserialize<DwsScan>(json);
                    }
                    catch
                    {
                        _logger.LogWarning("Failed to deserialize message: {Data}", json);
                    }

                    if (scan != null)
                    {
                        // Save to repository
                        await _repo.SaveAsync(scan);
                        _logger.LogInformation("Saved scan {ScanId} to DB (from JetStream)", scan.ScanId);

                        // Acknowledge the message only after successful save
                        await msg.AckAsync(cancellationToken: stoppingToken);
                    }
                    else
                    {
                         // Invalid message format, Ack to remove from queue or Nak to retry if appropriate? 
                         // For now, Ack to avoid poison pill loop if it's just bad JSON
                         _logger.LogWarning("Received invalid/null scan data, acknowledging to remove.");
                         await msg.AckAsync(cancellationToken: stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message from JetStream");
                    // Negative acknowledge - message will be redelivered
                    await msg.NakAsync(cancellationToken: stoppingToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("NATS consumer service is stopping");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Fatal error in NATS consumer service");
            throw;
        }
    }
}
