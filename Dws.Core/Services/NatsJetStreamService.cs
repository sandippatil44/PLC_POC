using NATS.Client.Core;
using NATS.Client.JetStream;
using NATS.Client.JetStream.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Dws.Core.Services;

/// <summary>
/// Manages NATS JetStream connection, stream, and consumer configuration
/// </summary>
public class NatsJetStreamService : IAsyncDisposable
{
    private readonly IConfiguration _config;
    private readonly ILogger<NatsJetStreamService> _logger;
    private NatsConnection? _natsConnection;
    private INatsJSContext? _jetStreamContext;
    private bool _initialized = false;

    public NatsJetStreamService(IConfiguration config, ILogger<NatsJetStreamService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public NatsConnection Connection => _natsConnection ?? throw new InvalidOperationException("Not initialized");
    public INatsJSContext JetStream => _jetStreamContext ?? throw new InvalidOperationException("Not initialized");

    public async Task InitializeAsync()
    {
        if (_initialized) return;

        var natsUrl = _config.GetValue<string>("Nats:Url") ?? "nats://localhost:4222";
        _logger.LogInformation("Connecting to NATS at {Url}", natsUrl);

        var opts = NatsOpts.Default with { Url = natsUrl };
        _natsConnection = new NatsConnection(opts);
        await _natsConnection.ConnectAsync();

        _jetStreamContext = new NatsJSContext(_natsConnection);
        await ConfigureJetStreamAsync();

        _initialized = true;
    }

    private async Task ConfigureJetStreamAsync()
    {
        var streamName = _config.GetValue<string>("JetStream:StreamName") ?? "DWS_STREAM";
        var subjects = _config.GetSection("JetStream:Subjects").Get<string[]>() ?? new[] { "shipment.>" };
        
        var streamConfig = new StreamConfig(streamName, subjects.ToList())
        {
            Retention = StreamConfigRetention.Limits,
            Storage = StreamConfigStorage.File,
            MaxMsgs = 100000,
            Discard = StreamConfigDiscard.Old
        };

        await _jetStreamContext!.CreateStreamAsync(streamConfig);
        _logger.LogInformation("Stream {StreamName} verified", streamName);

        // Pre-create consumers to ensure they exist with correct filters
        await CreateConsumerAsync(streamName, "dws-consumer", "shipment.>");
        await CreateConsumerAsync(streamName, "vision-consumer", "shipment.arrived");
    }

    private async Task CreateConsumerAsync(string stream, string name, string filter)
    {
        var consumerConfig = new ConsumerConfig(name)
        {
            DurableName = name,
            AckPolicy = ConsumerConfigAckPolicy.Explicit,
            FilterSubject = filter
        };
        await _jetStreamContext!.CreateOrUpdateConsumerAsync(stream, consumerConfig);
        _logger.LogInformation("Consumer {ConsumerName} verified with filter {Filter}", name, filter);
    }

    public async ValueTask DisposeAsync()
    {
        if (_natsConnection != null) await _natsConnection.DisposeAsync();
    }
}
