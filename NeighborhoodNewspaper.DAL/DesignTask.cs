using System.ComponentModel.DataAnnotations.Schema;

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
    [ForeignKey(nameof(AdId))]
    public Ad Ad { get; set; } = null!;

    [ForeignKey(nameof(DesignerId))]
    public User Designer { get; set; } = null!;

    public ICollection<DesignVersion> Versions { get; set; } = new List<DesignVersion>();
    public ICollection<MessageThread> Threads { get; set; } = new List<MessageThread>();
}