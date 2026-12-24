using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class MessageService : IMessageService
{
    private const string ManagerRole = "Manager";
    private const string NewMessageNotification = "NewMessage";

    private readonly IMessageRepository _messages;
    private readonly IThreadRepository _threads;
    private readonly IUserRepository _users;
    private readonly INotificationService _notifications;
    private readonly IFileService _files;
    private readonly IMapper _mapper;

    public MessageService(
        IMessageRepository messages,
        IThreadRepository threads,
        IUserRepository users,
        INotificationService notifications,
        IFileService files,
        IMapper mapper)
    {
        _messages = messages;
        _threads = threads;
        _users = users;
        _notifications = notifications;
        _files = files;
        _mapper = mapper;
    }

    public async Task<List<MessageDto>> GetAllAsync()
        => _mapper.Map<List<MessageDto>>(await _messages.GetAllAsync());

    public async Task<MessageDto?> GetByIdAsync(int id)
    {
        var message = await _messages.GetByIdAsync(id);
        return message == null ? null : _mapper.Map<MessageDto>(message);
    }

    public async Task<List<MessageDto>> GetByThreadIdAsync(int threadId)
        => _mapper.Map<List<MessageDto>>(await _messages.GetByThreadIdAsync(threadId));

    // null = השרשור לא קיים. SentAt נקבע ב-Repository
    public async Task<MessageDto?> AddAsync(MessagePostDto dto)
    {
        var thread = await _threads.GetByIdAsync(dto.ThreadId);
        if (thread == null) return null;

        if (await _users.GetByIdAsync(dto.SenderId) == null)
            throw new BusinessRuleException("השולח לא נמצא.");

        var message = _mapper.Map<Message>(dto);
        var created = await _messages.AddAsync(message);

        await NotifyOtherSideAsync(thread, dto.SenderId);

        var full = await _messages.GetByIdAsync(created.MessageId);
        return _mapper.Map<MessageDto>(full);
    }
    // הודעה עם תמונה מצורפת. null = השרשור לא קיים
    public async Task<MessageDto?> AddWithImageAsync(MessagePostDto dto, ImageUpload image)
    {
        var validated = await ImageValidator.ValidateAsync(image);
        await using var content = validated.Content;

        var created = await AddAsync(dto);
        if (created == null) return null;

        await _files.UploadAsync(new FilePostDto
        {
            UploadedBy = dto.SenderId,
            MessageId = created.MessageId,
            FileName = Path.GetFileName(image.FileName),
            MimeType = validated.MimeType,
            Size = content.Length
        }, content);

        return await GetByIdAsync(created.MessageId);
    }
    public async Task<bool> UpdateAsync(int id, MessageUpdateDto dto)
    {
        var existing = await _messages.GetByIdAsync(id);
        if (existing == null) return false;

        _mapper.Map(dto, existing);
        var updated = await _messages.UpdateAsync(existing);
        return updated != null;
    }

    public async Task<bool> DeleteAsync(int id)
        => await _messages.DeleteAsync(id);

    // ---------- קריאה וספירה ----------

    public async Task<MessageDto?> MarkAsReadAsync(int messageId)
    {
        var marked = await _messages.MarkAsReadAsync(messageId);
        if (marked == null) return null;

        var full = await _messages.GetByIdAsync(messageId);
        return _mapper.Map<MessageDto>(full);
    }

    public async Task<int> MarkThreadAsReadAsync(int threadId, int readerUserId)
        => await _messages.MarkThreadAsReadAsync(threadId, readerUserId);

    public async Task<int> CountUnreadByThreadAsync(int threadId, int userId)
        => await _messages.CountUnreadByThreadAsync(threadId, userId);

    public async Task<int> CountUnreadForCustomerAsync(int customerId, int userId)
        => await _messages.CountUnreadForCustomerAsync(customerId, userId);

    // ---------- עזר פרטי ----------

    // אם הלקוח כתב: התראה למנהלות. אחרת: התראה ללקוח
    private async Task NotifyOtherSideAsync(MessageThread thread, int senderId)
    {
        var customerUserId = thread.Customer.UserId;

        if (senderId == customerUserId)
        {
            var users = await _users.GetAllAsync();
            foreach (var manager in users.Where(u => u.Role == ManagerRole))
            {
                await _notifications.AddAsync(new NotificationPostDto
                {
                    UserId = manager.UserId,
                    Type = NewMessageNotification,
                    RelatedId = thread.ThreadId
                });
            }
        }
        else
        {
            await _notifications.AddAsync(new NotificationPostDto
            {
                UserId = customerUserId,
                Type = NewMessageNotification,
                RelatedId = thread.ThreadId
            });
        }
    }
}