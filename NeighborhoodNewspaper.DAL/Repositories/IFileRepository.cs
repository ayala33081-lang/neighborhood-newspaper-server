using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public interface IFileRepository
    {
        Task<List<FileRecord>> GetAllAsync();
        Task<FileRecord?> GetByIdAsync(int id);
        Task<FileRecord> AddAsync(FileRecord file);
        Task<FileRecord?> UpdateAsync(FileRecord file);
        Task<bool> DeleteAsync(int id);

        Task<List<FileRecord>> GetByAdIdAsync(int adId);
        Task<List<FileRecord>> GetByMessageIdAsync(int messageId);
        Task<FileRecord> UploadForAdAsync(FileRecord file, int adId);
        Task<FileRecord> UploadForMessageAsync(FileRecord file, int messageId);
    }
}
