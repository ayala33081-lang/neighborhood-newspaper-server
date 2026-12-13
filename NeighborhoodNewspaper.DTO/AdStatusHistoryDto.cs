namespace NeighborhoodNewspaper.DTO;

public class AdStatusHistoryDto
{
    public int AdStatusHistoryId { get; set; }
    public int AdId { get; set; }
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public int ChangedBy { get; set; }
    public string? ChangedByName { get; set; }
    public DateTime ChangedAt { get; set; }
}