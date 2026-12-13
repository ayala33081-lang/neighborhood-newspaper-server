using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class NotificationPostDto
{
    public int UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int RelatedId { get; set; }
}