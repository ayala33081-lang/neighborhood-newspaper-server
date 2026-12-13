using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public class AdStatusHistoryRepository : IAdStatusHistoryRepository
    {
        private readonly MyDbContext _context;

        public AdStatusHistoryRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdStatusHistory>> GetAllAsync()
        {
            return await _context.AdStatusHistories
                .Include(h => h.ChangedByUser)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<AdStatusHistory?> GetByIdAsync(int id)
        {
            return await _context.AdStatusHistories
                .Include(h => h.ChangedByUser)
                .FirstOrDefaultAsync(h => h.AdStatusHistoryId == id);
        }

        public async Task<AdStatusHistory> AddAsync(AdStatusHistory history)
        {
            await _context.AdStatusHistories.AddAsync(history);
            await _context.SaveChangesAsync();
            return history;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var history = await _context.AdStatusHistories.FindAsync(id);
            if (history == null)
                return false;

            _context.AdStatusHistories.Remove(history);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------- פונקציות כלליות ----------

        // היסטוריה לפי מודעה, מהישן לחדש, כולל מי ביצע את השינוי
        public async Task<List<AdStatusHistory>> GetByAdIdAsync(int adId)
        {
            return await _context.AdStatusHistories
                .Include(h => h.ChangedByUser)
                .AsNoTracking()
                .Where(h => h.AdId == adId)
                .OrderBy(h => h.ChangedAt)
                .ToListAsync();
        }

        // תיעוד שינוי סטטוס
        public async Task<AdStatusHistory> LogChangeAsync(int adId, string oldStatus, string newStatus, int changedBy)
        {
            var history = new AdStatusHistory
            {
                AdId = adId,
                OldStatus = oldStatus,
                NewStatus = newStatus,
                ChangedBy = changedBy,
                ChangedAt = DateTime.UtcNow
            };

            await _context.AdStatusHistories.AddAsync(history);
            await _context.SaveChangesAsync();
            return history;
        }
    }
}
