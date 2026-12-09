using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class PlacementRepository : IPlacementRepository
{
    private readonly MyDbContext _context;

    public PlacementRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<Placement?> GetByIdAsync(int id)
        => await _context.Placements.FindAsync(id);

    public async Task<List<Placement>> GetAllAsync()
        => await _context.Placements.ToListAsync();

    public async Task<List<Placement>> GetSpecialAsync()
        => await _context.Placements.Where(p => p.IsSpecial).ToListAsync();

    public async Task<Placement> AddAsync(Placement placement)
    {
        _context.Placements.Add(placement);
        await _context.SaveChangesAsync();
        return placement;
    }

    public async Task<bool> UpdateAsync(Placement placement)
    {
        _context.Placements.Update(placement);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var placement = await _context.Placements.FindAsync(id);
        if (placement == null) return false;
        _context.Placements.Remove(placement);
        return await _context.SaveChangesAsync() > 0;
    }
}