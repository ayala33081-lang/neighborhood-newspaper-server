namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IIssueRepository
{
    Task<Issue?> GetByIdAsync(int id);
    Task<List<Issue>> GetAllAsync();
    Task<Issue?> GetCurrentAsync();
    Task<Issue> AddAsync(Issue issue);
    Task<bool> UpdateAsync(Issue issue);
    Task<bool> DeleteAsync(int id);
}