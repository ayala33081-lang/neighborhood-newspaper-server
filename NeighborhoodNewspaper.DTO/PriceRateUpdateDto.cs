using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DTO;

public class PriceRateUpdateDto
{
    public string CustomerType { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime EffectiveFrom { get; set; }
}