using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

public class AdStatusHistoryPostDto
{
    [Required, Range(1, int.MaxValue)]
    public int AdId { get; set; }

    [Required, MaxLength(50)]
    public string OldStatus { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string NewStatus { get; set; } = string.Empty;

    [Required, Range(1, int.MaxValue)]
    public int ChangedBy { get; set; }
}