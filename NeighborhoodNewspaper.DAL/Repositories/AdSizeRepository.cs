using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class AdSizeRepository : IAdSizeRepository
{
    private readonly MyDbContext _context;

    public AdSizeRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<AdSize?> GetByIdAsync(int id)
        => await _context.AdSizes.FindAsync(id);

    public async Task<List<AdSize>> GetAllAsync()
        => await _context.AdSizes.ToListAsync();

    public async Task<AdSize> AddAsync(AdSize size)
    {
        _context.AdSizes.Add(size);
        await _context.SaveChangesAsync();
        return size;
    }

    public async Task<bool> UpdateAsync(AdSize size)
    {
        _context.AdSizes.Update(size);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var size = await _context.AdSizes.FindAsync(id);
        if (size == null) return false;
        _context.AdSizes.Remove(size);
        return await _context.SaveChangesAsync() > 0;
    }
}