using Microsoft.EntityFrameworkCore;

namespace NeighborhoodNewspaper.DAL.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly MyDbContext _context;

    public NotificationRepository(MyDbContext context)
    {
        _context = context;
    }

    public async Task<Notification?> GetByIdAsync(int id)
        => await _context.Notifications.FindAsync(id);

    public async Task<List<Notification>> GetAllAsync()
        => await _context.Notifications.ToListAsync();

    public async Task<List<Notification>> GetByUserAsync(int userId)
        => await _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.NotificationId)
            .ToListAsync();

    public async Task<List<Notification>> GetUnreadByUserAsync(int userId)
        => await _context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.NotificationId)
            .ToListAsync();

    public async Task<Notification> AddAsync(Notification notification)
    {
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task<bool> UpdateAsync(Notification notification)
    {
        _context.Notifications.Update(notification);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var notification = await _context.Notifications.FindAsync(id);
        if (notification == null) return false;
        _context.Notifications.Remove(notification);
        return await _context.SaveChangesAsync() > 0;
    }
}