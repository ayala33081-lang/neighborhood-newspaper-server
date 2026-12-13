using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class IssueRepository : IIssueRepository
{
    private readonly MyDbContext _context;

    public IssueRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<Issue?> GetByIdAsync(int id)
        => await _context.Issues.FindAsync(id);

    public async Task<List<Issue>> GetAllAsync()
        => await _context.Issues.ToListAsync();

    public async Task<Issue?> GetCurrentAsync()
        => await _context.Issues
            .Where(i => i.PublishDate >= DateTime.UtcNow)
            .OrderBy(i => i.PublishDate)
            .FirstOrDefaultAsync();

    public async Task<Issue> AddAsync(Issue issue)
    {
        _context.Issues.Add(issue);
        await _context.SaveChangesAsync();
        return issue;
    }

    public async Task<bool> UpdateAsync(Issue issue)
    {
        _context.Issues.Update(issue);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null) return false;
        _context.Issues.Remove(issue);
        return await _context.SaveChangesAsync() > 0;
    }
}