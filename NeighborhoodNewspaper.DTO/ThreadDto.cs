namespace NeighborhoodNewspaper.DTO;

public class ThreadDto
{
    public int ThreadId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string? CustomerBusinessName { get; set; }
    public int? AdId { get; set; }
}