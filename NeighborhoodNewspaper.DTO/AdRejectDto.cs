using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

// דחיית מודעה על ידי המנהלת, עם הערה
public class AdRejectDto
{
    [Required, MaxLength(1000)]
    public string Reason { get; set; } = string.Empty;
}