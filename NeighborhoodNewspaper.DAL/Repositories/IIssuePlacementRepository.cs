namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IIssuePlacementRepository
{
    Task<IssuePlacement?> GetByIdAsync(int id);
    Task<List<IssuePlacement>> GetAllAsync();
    Task<List<IssuePlacement>> GetByIssueAsync(int issueId);
    Task<IssuePlacement> AddAsync(IssuePlacement placement);
    Task<bool> UpdateAsync(IssuePlacement placement);
    Task<bool> DeleteAsync(int id);
}