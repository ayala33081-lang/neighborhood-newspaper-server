using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class BillingLineRepository : IBillingLineRepository
{
    private readonly MyDbContext _context;

    public BillingLineRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<BillingLine?> GetByIdAsync(int id)
        => await _context.BillingLines.FindAsync(id);

    public async Task<List<BillingLine>> GetAllAsync()
        => await _context.BillingLines.ToListAsync();

    public async Task<List<BillingLine>> GetByDocumentAsync(int billingDocumentId)
        => await _context.BillingLines
            .Where(l => l.BillingDocumentId == billingDocumentId)
            .ToListAsync();

    public async Task<BillingLine> AddAsync(BillingLine line)
    {
        _context.BillingLines.Add(line);
        await _context.SaveChangesAsync();
        return line;
    }

    public async Task<bool> UpdateAsync(BillingLine line)
    {
        _context.BillingLines.Update(line);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var line = await _context.BillingLines.FindAsync(id);
        if (line == null) return false;
        _context.BillingLines.Remove(line);
        return await _context.SaveChangesAsync() > 0;
    }
}