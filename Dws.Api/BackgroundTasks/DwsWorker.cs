namespace Dws.Api.BackgroundTasks;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

/// <summary>
/// DwsWorker is a background service that periodically reads data from a PLC, 
/// saves it to the repository, and manages leader election.
/// </summary>
public class DwsWorker : BackgroundService
{
    
    private readonly IPlcReader _plc;
    private readonly LeaderElection _leader;
    private readonly INatsPublisher _publisher;
    private readonly IConfiguration _config;
    private readonly ILogger<DwsWorker> _logger;

    /// <summary>
    /// Constructor for DwsWorker. Initializes dependencies for PLC reading, leader election, and NATS publishing.
    /// </summary>
    /// <param name="plc">PLC reader interface</param>
    /// <param name="leader">Leader election handler</param>
    /// <param name="publisher">NATS publisher</param>
    /// <param name="config">Configuration</param>
    /// <param name="logger">Logger</param>
    public DwsWorker(
        IPlcReader plc, 
        LeaderElection leader, 
        INatsPublisher publisher,
        IConfiguration config,
        ILogger<DwsWorker> logger)
    {
        _plc = plc;
        _leader = leader;
        _publisher = publisher;
        _config = config;
        _logger = logger;
    }

    /// <summary>
    /// Main execution loop for the background service. Attempts to acquire leadership,
    /// reads data from the PLC,
    /// publishes valid scans to NATS, and acknowledges processed scans.
    /// Runs until cancellation is requested.
    /// </summary>
    /// <param name="stoppingToken">Token to signal service stop</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var subject = _config.GetValue<string>("Nats:Subject") ?? "plc.data";

        while (!stoppingToken.IsCancellationRequested)
        {
            // Attempt to acquire leadership; only the leader performs work
            if (!await _leader.TryAcquireAsync())
            {
                await Task.Delay(2000, stoppingToken);
                continue;
            }

            try 
            {
                // Read scan from PLC
                var scan = _plc.Read();
                
                // If there's a valid ScanId or an Error, publish it
                if (scan.ScanId > 0 || !string.IsNullOrEmpty(scan.Error))
                {
                    var targetSubject = string.IsNullOrEmpty(scan.Error) ? subject : "shipment.error";
                    
                    // Publish scan (or error) to NATS
                    await _publisher.PublishAsync(targetSubject, scan);
                    
                    if (!string.IsNullOrEmpty(scan.Error))
                    {
                        _logger.LogWarning("Published PLC Error for Scan {ScanId} to {Subject}: {Error}", 
                            scan.ScanId, targetSubject, scan.Error);
                    }
                    else
                    {
                        _logger.LogInformation("Published scan {ScanId} to {Subject}", scan.ScanId, targetSubject);
                        
                        // Acknowledge PLC only after successful publish of a valid scan
                        _plc.WriteAck(scan.ScanId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DwsWorker loop");
            }

            // Wait before next iteration (market standard)
            await Task.Delay(200, stoppingToken);
        }
    }
}

//In summary: WriteAck is a handshake or 
//confirmation mechanism between your application and the PLC to ensure each scan is
// only processed once and to maintain synchronization.
