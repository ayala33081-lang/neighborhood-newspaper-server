using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        public int UserId { get; set; }          // FK -> Users
        public string Type { get; set; } = string.Empty;
        public int RelatedId { get; set; }
        public bool IsRead { get; set; }
        public DateTime? EmailSentAt { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}
