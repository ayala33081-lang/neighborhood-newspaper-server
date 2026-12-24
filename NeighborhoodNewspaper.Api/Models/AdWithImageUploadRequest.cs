using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.Api.Models;

public class AdWithImageUploadRequest
{
    [Required, Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required, Range(1, int.MaxValue)]
    public int SizeId { get; set; }

    public int? PreferredPlacementId { get; set; }

    [Required, MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    [Required]
    public IFormFile Image { get; set; } = null!;
}