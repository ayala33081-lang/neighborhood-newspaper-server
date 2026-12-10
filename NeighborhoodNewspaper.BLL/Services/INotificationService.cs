using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public interface INotificationService
{
    Task<NotificationDto?> GetByIdAsync(int id);
    Task<List<NotificationDto>> GetByUserAsync(int userId);
    Task<List<NotificationDto>> GetUnreadByUserAsync(int userId);
    Task<int> CountUnreadAsync(int userId);
    Task<NotificationDto> AddAsync(NotificationPostDto dto);
    Task<bool> MarkAsReadAsync(int id);
    Task<bool> MarkEmailSentAsync(int id);
    Task<bool> DeleteAsync(int id);
}