using Opc.Ua;
using Opc.Ua.Client;
using Models;

namespace Plc;

public class SiemensPlcReader
{
    private Session _session;

    public async Task Connect(string endpointUrl)
    {
        var config = new ApplicationConfiguration
        {
            ApplicationName = "SiemensPlcAdapter",
            ApplicationType = ApplicationType.Client,
            SecurityConfiguration = new SecurityConfiguration
            {
                AutoAcceptUntrustedCertificates = true,
                ApplicationCertificate = new CertificateIdentifier()
            },
            TransportConfigurations = new TransportConfigurationCollection(),
            TransportQuotas = new TransportQuotas { OperationTimeout = 15000 },
            ClientConfiguration = new ClientConfiguration()
        };

        await config.Validate(ApplicationType.Client);

        var endpoint = CoreClientUtils.SelectEndpoint(endpointUrl, false);
        var configuredEndpoint = new ConfiguredEndpoint(null, endpoint);

        _session = await Session.Create(
            config,
            configuredEndpoint,
            false,
            "Siemens-PLC-Session",
            60000,
            null,
            null
        );
    }

    public ScanEvent ReadScan()
    {
        if (_session == null || !_session.Connected)
            throw new InvalidOperationException("PLC session not connected");

        return new ScanEvent
        {
            Id = Guid.NewGuid(),
            StationId = "PLC-S7-01",
            Length = ReadDecimal("ns=3;s=Length"),
            Width  = ReadDecimal("ns=3;s=Width"),
            Height = ReadDecimal("ns=3;s=Height"),
            Weight = ReadDecimal("ns=3;s=Weight"),
            Source = "REAL_PLC",
            CreatedAt = DateTime.UtcNow
        };
    }

    private decimal ReadDecimal(string nodeId)
    {
        DataValue value = _session.ReadValue(nodeId);

        if (value.StatusCode != StatusCodes.Good)
            throw new Exception($"Bad OPC read: {nodeId}");

        return Convert.ToDecimal(value.Value);
    }
}
