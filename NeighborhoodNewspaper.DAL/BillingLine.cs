namespace NeighborhoodNewspaper.DAL;

public class BillingLine
{
    public int BillingLineId { get; set; }
    public int BillingDocumentId { get; set; }
    public int AdId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}