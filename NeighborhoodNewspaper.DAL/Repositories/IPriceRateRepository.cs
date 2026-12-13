namespace NeighborhoodNewspaper.DAL.Repositories;

public interface IPriceRateRepository
{
    Task<PriceRate?> GetByIdAsync(int id);
    Task<List<PriceRate>> GetAllAsync();
    Task<List<PriceRate>> GetRatesAsync(int sizeId, int placementId, string customerType);
    Task<PriceRate> AddAsync(PriceRate rate);
    Task<bool> UpdateAsync(PriceRate rate);
    Task<bool> DeleteAsync(int id);
}