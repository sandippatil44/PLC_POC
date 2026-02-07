namespace Models;

public class ScanEvent
{
    public Guid Id { get; set; }
    public string StationId { get; set; }
    public decimal Length { get; set; }
    public decimal Width { get; set; }
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string Source { get; set; }
    public DateTime CreatedAt { get; set; }
}
