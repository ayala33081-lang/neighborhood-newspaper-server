using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public NotificationService(INotificationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<NotificationDto?> GetByIdAsync(int id)
    {
        var notification = await _repository.GetByIdAsync(id);
        return notification == null ? null : _mapper.Map<NotificationDto>(notification);
    }

    public async Task<List<NotificationDto>> GetByUserAsync(int userId)
    {
        var notifications = await _repository.GetByUserAsync(userId);
        return _mapper.Map<List<NotificationDto>>(notifications);
    }

    public async Task<List<NotificationDto>> GetUnreadByUserAsync(int userId)
    {
        var notifications = await _repository.GetUnreadByUserAsync(userId);
        return _mapper.Map<List<NotificationDto>>(notifications);
    }

    public async Task<int> CountUnreadAsync(int userId)
    {
        var unread = await _repository.GetUnreadByUserAsync(userId);
        return unread.Count;
    }

    // זו הפונקציה שמודעות והודעות קוראות לה כדי ליצור התראה.
    // התראה חדשה תמיד מתחילה כלא נקראה, וללא שליחת מייל.
    public async Task<NotificationDto> AddAsync(NotificationPostDto dto)
    {
        var notification = _mapper.Map<Notification>(dto);
        notification.IsRead = false;
        notification.EmailSentAt = null;
        var created = await _repository.AddAsync(notification);
        return _mapper.Map<NotificationDto>(created);
    }

    public async Task<bool> MarkAsReadAsync(int id)
    {
        var notification = await _repository.GetByIdAsync(id);
        if (notification == null) return false;

        notification.IsRead = true;
        return await _repository.UpdateAsync(notification);
    }

    // רישום שנשלח מייל. בשלב הזה רק רושמים, בלי שליחה אמיתית.
    public async Task<bool> MarkEmailSentAsync(int id)
    {
        var notification = await _repository.GetByIdAsync(id);
        if (notification == null) return false;

        notification.EmailSentAt = DateTime.UtcNow;
        return await _repository.UpdateAsync(notification);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _repository.DeleteAsync(id);
}