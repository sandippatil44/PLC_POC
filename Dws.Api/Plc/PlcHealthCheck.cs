using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using S7.Net;

namespace Dws.Api.Plc;

public class PlcHealthCheck : IHealthCheck
{
    private readonly IConfiguration _cfg;
    public PlcHealthCheck(IConfiguration cfg)
    {
        _cfg = cfg;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var ip = _cfg.GetValue<string>("Plc:Ip", "192.168.0.1");
        var rack = _cfg.GetValue<short>("Plc:Rack", 0);
        var slot = _cfg.GetValue<short>("Plc:Slot", 1);
        try
        {
            // Use fully qualified name to avoid conflict with the namespace Dws.Api.Plc
            using var plc = new S7.Net.Plc(CpuType.S71200, ip, rack, slot);
            plc.Open();
            if (plc.IsConnected)
            {
                plc.Close();
                return Task.FromResult(HealthCheckResult.Healthy("PLC is reachable"));
            }
            return Task.FromResult(HealthCheckResult.Unhealthy("PLC not reachable"));
        }
        catch (System.Exception ex)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy($"PLC health check failed: {ex.Message}"));
        }
    }
}