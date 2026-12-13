using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeighborhoodNewspaper.DAL.Repositories
{
    public interface IMessageRepository
    {
        Task<List<Message>> GetAllAsync();
        Task<Message?> GetByIdAsync(int id);
        Task<Message> AddAsync(Message message);
        Task<Message?> UpdateAsync(Message message);
        Task<bool> DeleteAsync(int id);

        Task<List<Message>> GetByThreadIdAsync(int threadId);
        Task<Message?> MarkAsReadAsync(int messageId);
        Task<int> MarkThreadAsReadAsync(int threadId, int readerUserId);
        Task<int> CountUnreadByThreadAsync(int threadId, int userId);
        Task<int> CountUnreadForCustomerAsync(int customerId, int userId);
    }
}
