using Models;

namespace Plc;

public class SimulatedPlcReader
{
    private readonly Random _random = new();

    public ScanEvent Generate()
    {
        return new ScanEvent
        {
            Id = Guid.NewGuid(),
            StationId = "SIM-01",
            Length = RandomDecimal(10, 120),
            Width  = RandomDecimal(10, 120),
            Height = RandomDecimal(5, 80),
            Weight = RandomDecimal(1, 50),
            Source = "SIMULATOR",
            CreatedAt = DateTime.UtcNow
        };
    }

    private decimal RandomDecimal(int min, int max)
    {
        return (decimal)(_random.NextDouble() * (max - min) + min);
    }
}
