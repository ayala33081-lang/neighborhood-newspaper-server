namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IPlacementRepository
{
    Task<Placement?> GetByIdAsync(int id);
    Task<List<Placement>> GetAllAsync();
    Task<List<Placement>> GetSpecialAsync();
    Task<Placement> AddAsync(Placement placement);
    Task<bool> UpdateAsync(Placement placement);
    Task<bool> DeleteAsync(int id);
}