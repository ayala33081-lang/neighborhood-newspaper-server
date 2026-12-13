using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IBillingLineService
{
    Task<BillingLineDto?> GetByIdAsync(int id);
    Task<List<BillingLineDto>> GetByDocumentAsync(int billingDocumentId);
    Task<BillingLineDto?> AddAsync(BillingLinePostDto dto);
    Task<bool> UpdateAsync(int id, BillingLineUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}