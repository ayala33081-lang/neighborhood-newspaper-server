using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface IMessageService
{
    Task<List<MessageDto>> GetAllAsync();
    Task<MessageDto?> GetByIdAsync(int id);
    Task<List<MessageDto>> GetByThreadIdAsync(int threadId);
    Task<MessageDto?> AddAsync(MessagePostDto dto);
    Task<bool> UpdateAsync(int id, MessageUpdateDto dto);
    Task<bool> DeleteAsync(int id);

    Task<MessageDto?> MarkAsReadAsync(int messageId);
    Task<int> MarkThreadAsReadAsync(int threadId, int readerUserId);
    Task<int> CountUnreadByThreadAsync(int threadId, int userId);
    Task<int> CountUnreadForCustomerAsync(int customerId, int userId);
    Task<MessageDto?> AddWithImageAsync(MessagePostDto dto, ImageUpload image);
}