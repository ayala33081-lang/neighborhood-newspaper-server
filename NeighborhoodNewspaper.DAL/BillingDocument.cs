using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class BillingDocument
{
    public int BillingDocumentId { get; set; }
    public int CustomerId { get; set; }
    public int IssueId { get; set; }
    public decimal TotalAmount { get; set; }
    public int FileId { get; set; }
    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public CustomerProfile Customer { get; set; } = null!;

    [ForeignKey(nameof(IssueId))]
    public Issue Issue { get; set; } = null!;

    [ForeignKey(nameof(FileId))]
    public FileRecord File { get; set; } = null!;

    public ICollection<BillingLine> Lines { get; set; } = new List<BillingLine>();
}