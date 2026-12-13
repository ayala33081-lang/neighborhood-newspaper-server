using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class BillingLinePostDto
{
    public int BillingDocumentId { get; set; }
    public int AdId { get; set; }
    public string Description { get; set; } = string.Empty;
}