using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

// SentAt ו-ReadAt נקבעים בשרת
public class MessagePostDto
{
    [Required, Range(1, int.MaxValue)]
    public int ThreadId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int SenderId { get; set; }

    [Required, MaxLength(4000)]
    public string Body { get; set; } = string.Empty;
}