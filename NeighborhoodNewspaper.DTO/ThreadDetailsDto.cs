namespace NeighborhoodNewspaper.DTO;

// שרשור בודד כולל ההודעות (לפי סדר זמן)
public class ThreadDetailsDto : ThreadDto
{
    public List<MessageDto> Messages { get; set; } = new();
}