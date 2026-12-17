using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

public class FileUpdateDto
{
    [Required, MaxLength(260)]
    public string FileName { get; set; } = string.Empty;
}