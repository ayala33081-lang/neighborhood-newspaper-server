using System.ComponentModel.DataAnnotations.Schema;

namespace NeighborhoodNewspaper.DAL;

public class BillingLine
{
    public int BillingLineId { get; set; }
    public int BillingDocumentId { get; set; }
    public int AdId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    [ForeignKey(nameof(BillingDocumentId))]
    public BillingDocument BillingDocument { get; set; } = null!;

    [ForeignKey(nameof(AdId))]
    public Ad Ad { get; set; } = null!;
}