namespace NeighborhoodNewspaper.DAL;

public class DesignTask
{
    public int DesignTaskId { get; set; }
    public int AdId { get; set; }
    public int DesignerId { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public string Style { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
}