using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class IssuePlacementUpdateDto
{
    public int PageNumber { get; set; }
    public string PositionOnPage { get; set; } = string.Empty;
    public bool IsManual { get; set; }
}
