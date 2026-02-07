namespace Dws.Vision.Services;

public interface ICameraService
{
    Task<byte[]> CaptureImageAsync(string scanId);
}
