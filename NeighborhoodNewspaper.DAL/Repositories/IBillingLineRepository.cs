namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IBillingLineRepository
{
    Task<BillingLine?> GetByIdAsync(int id);
    Task<List<BillingLine>> GetAllAsync();
    Task<List<BillingLine>> GetByDocumentAsync(int billingDocumentId);
    Task<BillingLine> AddAsync(BillingLine line);
    Task<bool> UpdateAsync(BillingLine line);
    Task<bool> DeleteAsync(int id);
}