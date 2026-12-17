using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

// Path נקבע ב-Service אחרי שמירת הקובץ
public class FilePostDto
{
    [Required, Range(1, int.MaxValue)]
    public int UploadedBy { get; set; }

    public int? AdId { get; set; }
    public int? MessageId { get; set; }

    [Required, MaxLength(260)]
    public string FileName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string MimeType { get; set; } = string.Empty;

    [Range(1, long.MaxValue)]
    public long Size { get; set; }
}