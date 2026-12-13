using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public interface IThreadRepository
    {
        Task<List<MessageThread>> GetAllAsync();
        Task<MessageThread?> GetByIdAsync(int id);
        Task<MessageThread> AddAsync(MessageThread thread);
        Task<MessageThread?> UpdateAsync(MessageThread thread);
        Task<bool> DeleteAsync(int id);

        Task<List<MessageThread>> GetByCustomerIdAsync(int customerId);
        Task<MessageThread?> GetByAdIdAsync(int adId);
        Task<MessageThread?> GetGeneralByCustomerIdAsync(int customerId);
        Task<MessageThread> CreateAdThreadAsync(int customerId, int adId);
        Task<MessageThread> GetOrCreateGeneralThreadAsync(int customerId);
    }
}
