using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace NeighborhoodNewspaper.DTO;

public class CustomerProfilePostDto
{
    [Required]
    public int UserId { get; set; }

    [Required, MaxLength(200)]
    public string BusinessName { get; set; } = string.Empty;
}
