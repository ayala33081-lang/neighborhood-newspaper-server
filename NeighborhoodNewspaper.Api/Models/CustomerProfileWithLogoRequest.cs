using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.Api.Models;

public class CustomerProfileWithLogoRequest
{
    [Required, Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required, MaxLength(200)]
    public string BusinessName { get; set; } = string.Empty;

    [Required]
    public IFormFile Logo { get; set; } = null!;
}