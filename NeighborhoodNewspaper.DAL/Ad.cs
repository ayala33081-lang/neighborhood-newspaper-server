using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL
{
    public class Ad
    {
        [Key]
        public int AdId { get; set; }
        public int? CustomerId { get; set; }             // FK -> CustomerProfiles
        public int SizeId { get; set; }                  // FK -> AdSizes
        public int? PreferredPlacementId { get; set; }   // FK -> Placements
        public int? SourceAdId { get; set; }             // FK -> Ads 
        public string Track { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal ActualPrice { get; set; }
        public bool IsFiller { get; set; }
    }
}
