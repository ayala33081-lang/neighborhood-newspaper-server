using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

public class MessageUpdateDto
{
    [Required, MaxLength(4000)]
    public string Body { get; set; } = string.Empty;
}