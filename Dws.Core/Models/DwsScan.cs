namespace Dws.Core.Models;

public class DwsScan
{
    public int ScanId { get; set; }
    public float Weight { get; set; }
    public float Length { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public DateTime ReadTime { get; set; }
    public string? Error { get; set; }
    
    // Extensions for Image Integration
    public string? ImagePath { get; set; }
    public string ImageStatus { get; set; } = "Pending";
}
