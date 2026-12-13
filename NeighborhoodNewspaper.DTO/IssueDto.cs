using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class IssueDto
{
    public int IssueId { get; set; }
    public int IssueNumber { get; set; }
    public DateTime PublishDate { get; set; }
    public DateTime Deadline { get; set; }
    public int PageCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? ReportFileId { get; set; }
    public DateTime? ReportSentAt { get; set; }
}