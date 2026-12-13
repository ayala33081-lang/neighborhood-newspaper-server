namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IBillingDocumentRepository
{
    Task<BillingDocument?> GetByIdAsync(int id);
    Task<List<BillingDocument>> GetAllAsync();
    Task<List<BillingDocument>> GetByCustomerAsync(int customerId);
    Task<List<BillingDocument>> GetByIssueAsync(int issueId);
    Task<BillingDocument> AddAsync(BillingDocument document);
    Task<bool> UpdateAsync(BillingDocument document);
    Task<bool> DeleteAsync(int id);
}