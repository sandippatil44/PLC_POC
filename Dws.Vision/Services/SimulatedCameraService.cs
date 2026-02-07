namespace Dws.Vision.Services;

public class SimulatedCameraService : ICameraService
{
    private readonly ILogger<SimulatedCameraService> _logger;

    public SimulatedCameraService(ILogger<SimulatedCameraService> logger)
    {
        _logger = logger;
    }

    public async Task<byte[]> CaptureImageAsync(string scanId)
    {
        _logger.LogInformation("Simulating image capture for ScanId: {ScanId} (GDI-free)", scanId);
        
        // Return a dummy byte array that looks like a small JPEG 
        // (Simplified to a 100-byte array for testing to avoid dependencies)
        var dummyImage = new byte[1024];
        new Random().NextBytes(dummyImage);
        
        // Mock a small delay for image processing
        await Task.Delay(50);
        
        return dummyImage;
    }
}
