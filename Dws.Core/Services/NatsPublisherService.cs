using System.Text.Json;
using Microsoft.Extensions.Logging;
using Dws.Core.Interfaces;

namespace Dws.Core.Services;

public class NatsPublisherService : INatsPublisher
{
    private readonly NatsJetStreamService _natsService;
    private readonly ILogger<NatsPublisherService> _logger;

    public NatsPublisherService(NatsJetStreamService natsService, ILogger<NatsPublisherService> logger)
    {
        _natsService = natsService;
        _logger = logger;
    }

    public async Task PublishAsync<T>(string subject, T message)
    {
        var json = JsonSerializer.Serialize(message);
        var data = System.Text.Encoding.UTF8.GetBytes(json);
        await _natsService.JetStream.PublishAsync(subject, data);
        _logger.LogInformation("Published to {Subject}", subject);
    }
}
