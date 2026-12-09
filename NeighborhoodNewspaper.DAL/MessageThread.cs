using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class MessageThread
{
    [Key]
    public int ThreadId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int? AdId { get; set; }
    public int? DesignTaskId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public CustomerProfile Customer { get; set; } = null!;

    [ForeignKey(nameof(AdId))]
    public Ad? Ad { get; set; }

    [ForeignKey(nameof(DesignTaskId))]
    public DesignTask? DesignTask { get; set; }

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}