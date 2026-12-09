namespace NeighborhoodNewspaper.DAL;

public class BillingDocument
{
    public int BillingDocumentId { get; set; }
    public int CustomerId { get; set; }
    public int IssueId { get; set; }
    public decimal TotalAmount { get; set; }
    public int FileId { get; set; }
    public DateTime CreatedAt { get; set; }
}