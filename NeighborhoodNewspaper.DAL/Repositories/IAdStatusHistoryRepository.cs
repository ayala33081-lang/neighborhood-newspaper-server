using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public interface IAdStatusHistoryRepository
    {
        Task<List<AdStatusHistory>> GetAllAsync();
        Task<AdStatusHistory?> GetByIdAsync(int id);
        Task<AdStatusHistory> AddAsync(AdStatusHistory history);
        Task<bool> DeleteAsync(int id);

        Task<List<AdStatusHistory>> GetByAdIdAsync(int adId);
        Task<AdStatusHistory> LogChangeAsync(int adId, string oldStatus, string newStatus, int changedBy);
    }
}
