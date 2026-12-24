namespace NeighborhoodNewspaper.DTO;

public class FileDto
{
    public int FileId { get; set; }
    public int UploadedBy { get; set; }
    public string? UploadedByName { get; set; }
    public int? AdId { get; set; }
    public int? MessageId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = string.Empty;
    public long Size { get; set; }
    public string? DownloadUrl { get; set; }   // נקבע ב-Controller
}