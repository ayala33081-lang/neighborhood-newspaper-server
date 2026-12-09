using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL
{
    public class Placement
    {
        [Key]
        public int PlacementId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsSpecial { get; set; }
    }
}
