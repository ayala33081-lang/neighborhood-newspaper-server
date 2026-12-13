using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class PriceRateRepository : IPriceRateRepository
{
    private readonly MyDbContext _context;

    public PriceRateRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<PriceRate?> GetByIdAsync(int id)
        => await _context.PriceRates.FindAsync(id);

    public async Task<List<PriceRate>> GetAllAsync()
        => await _context.PriceRates.ToListAsync();

    public async Task<List<PriceRate>> GetRatesAsync(int sizeId, int placementId, string customerType)
        => await _context.PriceRates
            .Where(r => r.SizeId == sizeId
                     && r.PlacementId == placementId
                     && r.CustomerType == customerType)
            .OrderBy(r => r.PriceRateId)
            .ToListAsync();

    public async Task<PriceRate> AddAsync(PriceRate rate)
    {
        _context.PriceRates.Add(rate);
        await _context.SaveChangesAsync();
        return rate;
    }

    public async Task<bool> UpdateAsync(PriceRate rate)
    {
        _context.PriceRates.Update(rate);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rate = await _context.PriceRates.FindAsync(id);
        if (rate == null) return false;
        _context.PriceRates.Remove(rate);
        return await _context.SaveChangesAsync() > 0;
    }
}