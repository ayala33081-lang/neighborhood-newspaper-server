using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.Api.Models;

public class FileUploadRequest
{
    [Required]
    public IFormFile File { get; set; } = null!;

    [Required, Range(1, int.MaxValue)]
    public int UploadedBy { get; set; }

    // בדיוק אחד משני אלה: מודעה או הודעה
    public int? AdId { get; set; }
    public int? MessageId { get; set; }
}