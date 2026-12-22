using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.Api.Models;

public class MessageWithImageRequest
{
    [Required, Range(1, int.MaxValue)]
    public int ThreadId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int SenderId { get; set; }

    // אפשר לשלוח תמונה בלי טקסט
    [MaxLength(4000)]
    public string? Body { get; set; }

    [Required]
    public IFormFile Image { get; set; } = null!;
}