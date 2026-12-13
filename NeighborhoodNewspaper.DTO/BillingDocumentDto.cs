using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace NeighborhoodNewspaper.DTO;

public class BillingDocumentDto
{
    public int BillingDocumentId { get; set; }
    public int CustomerId { get; set; }
    public int IssueId { get; set; }
    public decimal TotalAmount { get; set; }
    public int FileId { get; set; }
    public DateTime CreatedAt { get; set; }
}
