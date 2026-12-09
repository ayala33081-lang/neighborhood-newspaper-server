using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace NeighborhoodNewspaper.DAL
{
    public class PriceRate
    {
        [Key]
        public int PriceRateId { get; set; }
        public int SizeId { get; set; }          // FK -> AdSizes
        public int PlacementId { get; set; }     // FK -> Placements
        public string CustomerType { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public DateTime EffectiveFrom { get; set; }
        [ForeignKey(nameof(SizeId))]
        public AdSize Size { get; set; } = null!;

        [ForeignKey(nameof(PlacementId))]
        public Placement Placement { get; set; } = null!;
    }
}
