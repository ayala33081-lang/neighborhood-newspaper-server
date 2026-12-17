namespace NeighborhoodNewspaper.DTO;

public class MessageDto
{
    public int MessageId { get; set; }
    public int ThreadId { get; set; }
    public int SenderId { get; set; }
    public string? SenderName { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public List<FileDto> Files { get; set; } = new();
}