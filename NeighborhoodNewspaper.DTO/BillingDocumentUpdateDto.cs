using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace NeighborhoodNewspaper.DTO;

public class BillingDocumentUpdateDto
{
    public decimal TotalAmount { get; set; }
    public int FileId { get; set; }
}