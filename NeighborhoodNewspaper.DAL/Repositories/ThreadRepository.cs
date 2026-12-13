using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public class ThreadRepository : IThreadRepository
    {
        private readonly MyDbContext _context;

        private const string AdThreadType = "Ad";           // שרשור מודעה: לקוח מול מנהלת
        private const string GeneralThreadType = "General"; // שיחה כללית של לקוח

        public ThreadRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<MessageThread>> GetAllAsync()
        {
            return await _context.Threads
                .Include(t => t.Customer)
                .Include(t => t.Ad)
                .AsNoTracking()
                .ToListAsync();
        }

        // שרשור בודד: כולל ההודעות לפי סדר זמן
        public async Task<MessageThread?> GetByIdAsync(int id)
        {
            return await _context.Threads
                .Include(t => t.Customer)
                .Include(t => t.Ad)
                .Include(t => t.Messages.OrderBy(m => m.SentAt))
                    .ThenInclude(m => m.Sender)
                .AsSplitQuery()
                .FirstOrDefaultAsync(t => t.ThreadId == id);
        }

        public async Task<MessageThread> AddAsync(MessageThread thread)
        {
            await _context.Threads.AddAsync(thread);
            await _context.SaveChangesAsync();
            return thread;
        }

        public async Task<MessageThread?> UpdateAsync(MessageThread thread)
        {
            var existing = await _context.Threads.FindAsync(thread.ThreadId);
            if (existing == null)
                return null;

            existing.Type = thread.Type;
            // CustomerId ו-AdId לא משתנים אחרי יצירה

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var thread = await _context.Threads.FindAsync(id);
            if (thread == null)
                return false;

            _context.Threads.Remove(thread);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------- פונקציות כלליות ----------

        public async Task<List<MessageThread>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Threads
                .Include(t => t.Ad)
                .AsNoTracking()
                .Where(t => t.CustomerId == customerId)
                .ToListAsync();
        }

        // שרשור המודעה (לקוח מול מנהלת)
        public async Task<MessageThread?> GetByAdIdAsync(int adId)
        {
            return await _context.Threads
                .Include(t => t.Customer)
                .FirstOrDefaultAsync(t => t.AdId == adId && t.Type == AdThreadType);
        }

        // השיחה הכללית של לקוח (לא קשורה למודעה)
        public async Task<MessageThread?> GetGeneralByCustomerIdAsync(int customerId)
        {
            return await _context.Threads
                .FirstOrDefaultAsync(t => t.CustomerId == customerId
                                       && t.AdId == null
                                       && t.Type == GeneralThreadType);
        }

        public async Task<MessageThread> CreateAdThreadAsync(int customerId, int adId)
        {
            var thread = new MessageThread
            {
                Type = AdThreadType,
                CustomerId = customerId,
                AdId = adId
            };

            await _context.Threads.AddAsync(thread);
            await _context.SaveChangesAsync();
            return thread;
        }

        // אם אין עדיין שיחה כללית ללקוח, יוצרים אחת
        public async Task<MessageThread> GetOrCreateGeneralThreadAsync(int customerId)
        {
            var existing = await GetGeneralByCustomerIdAsync(customerId);
            if (existing != null)
                return existing;

            var thread = new MessageThread
            {
                Type = GeneralThreadType,
                CustomerId = customerId,
                AdId = null
            };

            await _context.Threads.AddAsync(thread);
            await _context.SaveChangesAsync();
            return thread;
        }
    }
}
