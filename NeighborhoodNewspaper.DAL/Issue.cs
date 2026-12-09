using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class Issue
{
    public int IssueId { get; set; }
    public int IssueNumber { get; set; }
    public DateTime PublishDate { get; set; }
    public DateTime Deadline { get; set; }
    public int PageCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? ReportFileId { get; set; }
    public DateTime? ReportSentAt { get; set; }
    [ForeignKey(nameof(ReportFileId))]
    public FileRecord? ReportFile { get; set; }

    public ICollection<IssuePlacement> Placements { get; set; } = new List<IssuePlacement>();
    public ICollection<BillingDocument> BillingDocuments { get; set; } = new List<BillingDocument>();
}