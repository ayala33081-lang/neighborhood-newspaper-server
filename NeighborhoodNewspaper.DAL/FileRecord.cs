using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL
{
    public class FileRecord
    {
        [Key]
        public int FileId { get; set; }
        public int UploadedBy { get; set; }      // FK -> Users
        public int? AdId { get; set; }           // FK -> Ads
        public int? MessageId { get; set; }      // FK -> Messages 
        public string FileName { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
        public long Size { get; set; }
        [ForeignKey(nameof(UploadedBy))]
        public User UploadedByUser { get; set; } = null!;

        [ForeignKey(nameof(AdId))]
        public Ad? Ad { get; set; }

        [ForeignKey(nameof(MessageId))]
        public Message? Message { get; set; }
    }
}
