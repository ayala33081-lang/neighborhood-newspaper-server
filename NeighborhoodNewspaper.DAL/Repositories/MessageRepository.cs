using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly MyDbContext _context;

        public MessageRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<Message>> GetAllAsync()
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Message?> GetByIdAsync(int id)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Files)
                .FirstOrDefaultAsync(m => m.MessageId == id);
        }

        public async Task<Message> AddAsync(Message message)
        {
            message.SentAt = DateTime.UtcNow;
            message.ReadAt = null;

            await _context.Messages.AddAsync(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<Message?> UpdateAsync(Message message)
        {
            var existing = await _context.Messages.FindAsync(message.MessageId);
            if (existing == null)
                return null;

            existing.Body = message.Body;
            // ThreadId, SenderId, SentAt לא משתנים

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message == null)
                return false;

            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------- פונקציות כלליות ----------

        // הודעות לפי שרשור, מהישנה לחדשה
        public async Task<List<Message>> GetByThreadIdAsync(int threadId)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Files)
                .AsNoTracking()
                .Where(m => m.ThreadId == threadId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<Message?> MarkAsReadAsync(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null)
                return null;

            if (message.ReadAt == null)
            {
                message.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
            return message;
        }

        // מסמן כנקראו את כל ההודעות בשרשור שלא נשלחו על ידי הקורא
        public async Task<int> MarkThreadAsReadAsync(int threadId, int readerUserId)
        {
            var unread = await _context.Messages
                .Where(m => m.ThreadId == threadId
                         && m.SenderId != readerUserId
                         && m.ReadAt == null)
                .ToListAsync();

            var now = DateTime.UtcNow;
            foreach (var m in unread)
                m.ReadAt = now;

            await _context.SaveChangesAsync();
            return unread.Count;
        }

        // ספירת הודעות שלא נקראו בשרשור (לא כולל הודעות של המשתמש עצמו)
        public async Task<int> CountUnreadByThreadAsync(int threadId, int userId)
        {
            return await _context.Messages
                .CountAsync(m => m.ThreadId == threadId
                              && m.SenderId != userId
                              && m.ReadAt == null);
        }

        // ספירת הודעות שלא נקראו בכל השרשורים של לקוח
        public async Task<int> CountUnreadForCustomerAsync(int customerId, int userId)
        {
            return await _context.Messages
                .CountAsync(m => m.Thread.CustomerId == customerId
                              && m.SenderId != userId
                              && m.ReadAt == null);
        }
    }
}
