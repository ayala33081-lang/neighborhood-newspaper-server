using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
