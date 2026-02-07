namespace Dws.Api.Plc;

public interface IPlcReader
{
    DwsScan Read();
    void WriteAck(int scanId);
}
