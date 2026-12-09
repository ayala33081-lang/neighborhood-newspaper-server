using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL
{
    public class AdSize
    {
        [Key]
        public int SizeId { get; set; }
        public string Name { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal PageFraction { get; set; }
        public int WidthUnits { get; set; }
        public int HeightUnits { get; set; }
    }
}
