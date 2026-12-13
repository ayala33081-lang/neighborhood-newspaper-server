namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IAdSizeRepository
{
    Task<AdSize?> GetByIdAsync(int id);
    Task<List<AdSize>> GetAllAsync();
    Task<AdSize> AddAsync(AdSize size);
    Task<bool> UpdateAsync(AdSize size);
    Task<bool> DeleteAsync(int id);
}