using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DAL;

public class MessageThread
{
    [Key]
    public int ThreadId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int? AdId { get; set; }
    public int? DesignTaskId { get; set; }
}