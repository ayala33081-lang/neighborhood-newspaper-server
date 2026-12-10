using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class IssuePlacementDto
{
    public int IssuePlacementId { get; set; }
    public int IssueId { get; set; }
    public int AdId { get; set; }
    public int PageNumber { get; set; }
    public string PositionOnPage { get; set; } = string.Empty;
    public bool IsManual { get; set; }
}