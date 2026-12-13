using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace NeighborhoodNewspaper.DAL.Repositories
{
    public class FileRepository : IFileRepository
    {
        private readonly MyDbContext _context;

        public FileRepository(MyDbContext context)
        {
            _context = context;
        }

        public async Task<List<FileRecord>> GetAllAsync()
        {
            return await _context.Files
                .Include(f => f.UploadedByUser)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<FileRecord?> GetByIdAsync(int id)
        {
            return await _context.Files
                .Include(f => f.UploadedByUser)
                .FirstOrDefaultAsync(f => f.FileId == id);
        }

        public async Task<FileRecord> AddAsync(FileRecord file)
        {
            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();
            return file;
        }

        public async Task<FileRecord?> UpdateAsync(FileRecord file)
        {
            var existing = await _context.Files.FindAsync(file.FileId);
            if (existing == null)
                return null;

            existing.FileName = file.FileName;
            existing.Path = file.Path;
            existing.MimeType = file.MimeType;
            existing.Size = file.Size;
            // UploadedBy, AdId, MessageId לא משתנים אחרי יצירה

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var file = await _context.Files.FindAsync(id);
            if (file == null)
                return false;

            _context.Files.Remove(file);
            await _context.SaveChangesAsync();
            return true;
        }

        // ---------- פונקציות כלליות ----------

        public async Task<List<FileRecord>> GetByAdIdAsync(int adId)
        {
            return await _context.Files
                .Include(f => f.UploadedByUser)
                .AsNoTracking()
                .Where(f => f.AdId == adId)
                .ToListAsync();
        }

        public async Task<List<FileRecord>> GetByMessageIdAsync(int messageId)
        {
            return await _context.Files
                .Include(f => f.UploadedByUser)
                .AsNoTracking()
                .Where(f => f.MessageId == messageId)
                .ToListAsync();
        }

        // העלאת קובץ למודעה
        public async Task<FileRecord> UploadForAdAsync(FileRecord file, int adId)
        {
            file.AdId = adId;
            file.MessageId = null;

            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();
            return file;
        }

        // העלאת קובץ להודעה
        public async Task<FileRecord> UploadForMessageAsync(FileRecord file, int messageId)
        {
            file.MessageId = messageId;
            file.AdId = null;

            await _context.Files.AddAsync(file);
            await _context.SaveChangesAsync();
            return file;
        }
    }
}
