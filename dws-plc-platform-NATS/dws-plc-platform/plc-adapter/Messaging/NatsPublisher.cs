using NATS.Client;
using System.Text.Json;
using Models;

namespace Messaging;

public class NatsPublisher
{
    private readonly IConnection _connection;

    public NatsPublisher(string url)
    {
        _connection = new ConnectionFactory().CreateConnection(url);
    }

    public void Publish(ScanEvent scan)
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(scan);
        _connection.Publish("scan.raw", data);
    }
}
