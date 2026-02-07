namespace Dws.Api.Plc;

public class SimulatedPlcReader : IPlcReader
{
    private int _scanId = 0;
    private const int MAX_SCANS = 1000;
    private readonly Random _rnd = new();
    private readonly ILogger<SimulatedPlcReader> _logger;


    public SimulatedPlcReader(
        IConfiguration cfg, 
        ILogger<SimulatedPlcReader> logger)
    {
        _logger = logger;
    }

    public DwsScan Read()
    {
        // Simulate real-world parcel frequency
        if (_rnd.Next(1, 100) > 10) // 10% chance per call
        {
            return new DwsScan { ScanId = 0 };
        }

        _scanId++;

        var scan = new DwsScan
        {
            ScanId = _scanId,
            Weight = 1 + (float)(_rnd.NextDouble() * 30),
            Length = 10 + (float)(_rnd.NextDouble() * 120),
            Width = 10 + (float)(_rnd.NextDouble() * 120),
            Height = 5 + (float)(_rnd.NextDouble() * 80),
            ReadTime = DateTime.UtcNow,
            ImageStatus = "Pending"
        };

        return scan;
    }

    public void WriteAck(int scanId)
    {
        _logger.LogInformation("PLC Ack received for Scan {ScanId}", scanId);
    }
}
