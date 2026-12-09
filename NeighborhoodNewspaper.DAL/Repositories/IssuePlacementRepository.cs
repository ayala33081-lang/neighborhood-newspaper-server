using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class IssuePlacementRepository : IIssuePlacementRepository
{
    private readonly MyDbContext _context;

    public IssuePlacementRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<IssuePlacement?> GetByIdAsync(int id)
        => await _context.IssuePlacements.FindAsync(id);

    public async Task<List<IssuePlacement>> GetAllAsync()
        => await _context.IssuePlacements.ToListAsync();

    public async Task<List<IssuePlacement>> GetByIssueAsync(int issueId)
        => await _context.IssuePlacements
            .Where(p => p.IssueId == issueId)
            .OrderBy(p => p.PageNumber)
            .ToListAsync();

    public async Task<IssuePlacement> AddAsync(IssuePlacement placement)
    {
        _context.IssuePlacements.Add(placement);
        await _context.SaveChangesAsync();
        return placement;
    }

    public async Task<bool> UpdateAsync(IssuePlacement placement)
    {
        _context.IssuePlacements.Update(placement);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var placement = await _context.IssuePlacements.FindAsync(id);
        if (placement == null) return false;
        _context.IssuePlacements.Remove(placement);
        return await _context.SaveChangesAsync() > 0;
    }
}