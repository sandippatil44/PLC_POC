using S7.Net;

namespace Dws.Api.Plc;

/// <summary>
/// Real PLC reader for Siemens S7-1200 using S7netplus.
/// </summary>
public class RealPlcReader : IPlcReader, IDisposable
{
    private readonly string _ip;
    private readonly short _rack;
    private readonly short _slot;
    private readonly IConfiguration _cfg;
    private readonly ILogger<RealPlcReader> _logger;
    private S7.Net.Plc? _plc;
    private readonly object _lock = new();

    public RealPlcReader(
        IConfiguration cfg, 
        ILogger<RealPlcReader> logger)
    {
        _cfg = cfg;
        _logger = logger;
        _ip = cfg.GetValue<string>("Plc:Ip", "192.168.0.1");
        _rack = cfg.GetValue<short>("Plc:Rack", 0);
        _slot = cfg.GetValue<short>("Plc:Slot", 1);
    }

    private void EnsureConnected()
    {
        lock (_lock)
        {
            if (_plc == null)
            {
                _plc = new S7.Net.Plc(CpuType.S71200, _ip, _rack, _slot);
            }

            if (!_plc.IsConnected)
            {
                try
                {
                    _plc.Open();
                    _logger.LogInformation("Connected to PLC at {Ip}", _ip);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to connect to PLC at {Ip}", _ip);
                }
            }
        }
    }

    public DwsScan Read()
    {
        EnsureConnected();

        lock (_lock)
        {
            if (_plc == null || !_plc.IsConnected)
            {
                return new DwsScan { Error = "PLC not connected", ReadTime = DateTime.UtcNow };
            }

            try
            {
                // Read a data block (DB1, starting at byte 0, length 20)
                // Offset 0: ScanId (Int32)
                // Offset 4: Weight (Real)
                // Offset 8: Length (Real)
                // Offset 12: Width (Real)
                // Offset 16: Height (Real)
                var buffer = _plc.ReadBytes(DataType.DataBlock, 1, 0, 20);

                var scan = new DwsScan
                {
                    ScanId = BitConverter.ToInt32(buffer, 0),
                    Weight = BitConverter.ToSingle(buffer, 4),
                    Length = BitConverter.ToSingle(buffer, 8),
                    Width  = BitConverter.ToSingle(buffer, 12),
                    Height = BitConverter.ToSingle(buffer, 16),
                    ReadTime = DateTime.UtcNow,
                    ImageStatus = "Pending"
                };

                // Filter out empty scans (e.g., ScanId 0)
                return scan;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading from PLC");
                return new DwsScan { Error = ex.Message, ReadTime = DateTime.UtcNow };
            }
        }
    }

    public void WriteAck(int scanId)
    {
        EnsureConnected();

        lock (_lock)
        {
            if (_plc == null || !_plc.IsConnected)
            {
                _logger.LogWarning("Cannot write Ack: PLC not connected");
                return;
            }

            try
            {
                _logger.LogInformation("Writing PLC Ack for Scan {ScanId} to DB1.DBX20.0", scanId);
                
                // Write 'true' to Bit 0 of Byte 20 in DB1
                _plc.WriteBit(DataType.DataBlock, 1, 20, 0, true);
                
                // Optional: Short delay or immediately toggle back if the PLC expects a pulse
                // _plc.WriteBit(DataType.DataBlock, 1, 20, 0, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to write Ack to PLC");
            }
        }
    }

    public void Dispose()
    {
        _plc?.Close();
        _plc = null;
    }
}
