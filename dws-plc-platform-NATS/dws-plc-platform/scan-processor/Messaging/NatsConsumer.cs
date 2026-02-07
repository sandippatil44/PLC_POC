
using NATS.Client;
using Models;
using System.Text.Json;
using Persistence;

namespace Messaging;

public class NatsConsumer
{
    private readonly IConnection _connection;
    private readonly PostgresWriter _writer;

    public NatsConsumer(string natsUrl, PostgresWriter writer)
    {
        _connection = new ConnectionFactory().CreateConnection(natsUrl);
        _writer = writer;
    }

    public void Start()
    {
        var sub = _connection.SubscribeSync("scan.raw");
        while (true)
        {
            var msg = sub.NextMessage();
            var scan = JsonSerializer.Deserialize<ScanEvent>(msg.Data);
            _writer.Save(scan);
        }
    }
}
