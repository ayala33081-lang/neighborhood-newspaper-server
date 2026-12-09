using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL
{
    public class CustomerProfile
    {
        [Key]
        public int CustomerId { get; set; }
        public int UserId { get; set; }          // FK -> Users
        public string BusinessName { get; set; } = string.Empty;
        public int? LogoFileId { get; set; }     // FK -> Files 
        public bool IsRegular { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(LogoFileId))]
        public FileRecord? LogoFile { get; set; }

        public ICollection<Ad> Ads { get; set; } = new List<Ad>();
        public ICollection<MessageThread> Threads { get; set; } = new List<MessageThread>();
        public ICollection<BillingDocument> BillingDocuments { get; set; } = new List<BillingDocument>();
    }
}
