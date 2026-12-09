using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL
{
    public class AdStatusHistory
    {
        [Key]
        public int AdStatusHistoryId { get; set; }
        public int AdId { get; set; }            // FK -> Ads
        public string OldStatus { get; set; } = string.Empty;
        public string NewStatus { get; set; } = string.Empty;
        public int ChangedBy { get; set; }       // FK -> Users
        public DateTime ChangedAt { get; set; }
        [ForeignKey(nameof(AdId))]
        public Ad Ad { get; set; } = null!;

        [ForeignKey(nameof(ChangedBy))]
        public User ChangedByUser { get; set; } = null!;
    }
}
