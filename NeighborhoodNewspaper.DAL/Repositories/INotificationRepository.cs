namespace NeighborhoodNewspaper.DAL.Repositories;

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(int id);
    Task<List<Notification>> GetAllAsync();
    Task<List<Notification>> GetByUserAsync(int userId);
    Task<List<Notification>> GetUnreadByUserAsync(int userId);
    Task<Notification> AddAsync(Notification notification);
    Task<bool> UpdateAsync(Notification notification);
    Task<bool> DeleteAsync(int id);
}