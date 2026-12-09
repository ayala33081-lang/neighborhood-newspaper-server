using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class BillingDocumentRepository : IBillingDocumentRepository
{
    private readonly MyDbContext _context;

    public BillingDocumentRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<BillingDocument?> GetByIdAsync(int id)
        => await _context.BillingDocuments.FindAsync(id);

    public async Task<List<BillingDocument>> GetAllAsync()
        => await _context.BillingDocuments.ToListAsync();

    public async Task<List<BillingDocument>> GetByCustomerAsync(int customerId)
        => await _context.BillingDocuments
            .Where(d => d.CustomerId == customerId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

    public async Task<List<BillingDocument>> GetByIssueAsync(int issueId)
        => await _context.BillingDocuments
            .Where(d => d.IssueId == issueId)
            .ToListAsync();

    public async Task<BillingDocument> AddAsync(BillingDocument document)
    {
        _context.BillingDocuments.Add(document);
        await _context.SaveChangesAsync();
        return document;
    }

    public async Task<bool> UpdateAsync(BillingDocument document)
    {
        _context.BillingDocuments.Update(document);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var document = await _context.BillingDocuments.FindAsync(id);
        if (document == null) return false;
        _context.BillingDocuments.Remove(document);
        return await _context.SaveChangesAsync() > 0;
    }
}