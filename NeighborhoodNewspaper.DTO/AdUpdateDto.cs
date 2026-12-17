// AdUpdateDto.cs
using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

// שינוי סטטוס ומחיר נעשים בפעולות ייעודיות, לא כאן
public class AdUpdateDto
{
    [Required, Range(1, int.MaxValue)]
    public int SizeId { get; set; }

    public int? PreferredPlacementId { get; set; }

    [Required, MaxLength(2000)]
    public string Text { get; set; } = string.Empty;
}