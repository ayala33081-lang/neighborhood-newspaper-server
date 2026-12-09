using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class Message
{
    public int MessageId { get; set; }
    public int ThreadId { get; set; }
    public int SenderId { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public DateTime? ReadAt { get; set; }
    [ForeignKey(nameof(ThreadId))]
    public MessageThread Thread { get; set; } = null!;

    [ForeignKey(nameof(SenderId))]
    public User Sender { get; set; } = null!;

    public ICollection<FileRecord> Files { get; set; } = new List<FileRecord>();
}