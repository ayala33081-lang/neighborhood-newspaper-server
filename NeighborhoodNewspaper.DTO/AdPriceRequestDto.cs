using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

// בקשת חישוב מחיר לפני שליחה (מסך "גודל, מיקום ומחיר")
public class AdPriceRequestDto
{
    [Required, Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int SizeId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int PlacementId { get; set; }
}