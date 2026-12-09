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

        // ---------- Navigation Properties ----------
        [ForeignKey(nameof(CustomerId))]
        public CustomerProfile? Customer { get; set; }

        [ForeignKey(nameof(SizeId))]
        public AdSize Size { get; set; } = null!;

        [ForeignKey(nameof(PreferredPlacementId))]
        public Placement? PreferredPlacement { get; set; }

        [ForeignKey(nameof(SourceAdId))]
        public Ad? SourceAd { get; set; }

        public ICollection<Ad> DerivedAds { get; set; } = new List<Ad>();
        public ICollection<AdStatusHistory> StatusHistory { get; set; } = new List<AdStatusHistory>();
        public ICollection<FileRecord> Files { get; set; } = new List<FileRecord>();
        public ICollection<DesignTask> DesignTasks { get; set; } = new List<DesignTask>();
        public ICollection<MessageThread> Threads { get; set; } = new List<MessageThread>();
        public ICollection<IssuePlacement> IssuePlacements { get; set; } = new List<IssuePlacement>();
        public ICollection<BillingLine> BillingLines { get; set; } = new List<BillingLine>();
    }
}