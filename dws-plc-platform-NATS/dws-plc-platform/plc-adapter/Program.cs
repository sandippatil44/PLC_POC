using Models;
using Plc;
using Messaging;

var mode = Environment.GetEnvironmentVariable("PLC_MODE");
var natsUrl = Environment.GetEnvironmentVariable("NATS_URL");

var publisher = new NatsPublisher(natsUrl);

if (mode == "REAL")
{
    var endpoint = Environment.GetEnvironmentVariable("PLC_ENDPOINT");
    var plc = new SiemensPlcReader();
    await plc.Connect(endpoint);

    while (true)
    {
        var scan = plc.ReadScan();
        publisher.Publish(scan);
        Thread.Sleep(100);
    }
}
else
{
    var sim = new SimulatedPlcReader();
    while (true)
    {
        publisher.Publish(sim.Generate());
        Thread.Sleep(10); // 100 TPS (change for load)
    }
}
