using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class PlacementUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public bool IsSpecial { get; set; }
}