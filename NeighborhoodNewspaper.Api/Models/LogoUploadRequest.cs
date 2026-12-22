using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.Api.Models;

public class LogoUploadRequest
{
    [Required]
    public IFormFile Logo { get; set; } = null!;
}