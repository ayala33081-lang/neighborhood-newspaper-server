using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IBillingDocumentService
{
    Task<BillingDocumentDto?> GetByIdAsync(int id);
    Task<List<BillingDocumentDto>> GetAllAsync();
    Task<List<BillingDocumentDto>> GetByCustomerAsync(int customerId);
    Task<List<BillingDocumentDto>> GetByIssueAsync(int issueId);
    Task<BillingDocumentDto> AddAsync(BillingDocumentPostDto dto);
    Task<bool> UpdateAsync(int id, BillingDocumentUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<decimal?> RecalculateTotalAsync(int id);
}
