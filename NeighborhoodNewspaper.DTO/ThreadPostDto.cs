using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

// AdId ריק = שיחה כללית של הלקוח
public class ThreadPostDto
{
    [Required, Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    public int? AdId { get; set; }
}