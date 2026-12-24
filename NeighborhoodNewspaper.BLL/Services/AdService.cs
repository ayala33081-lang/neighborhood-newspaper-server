using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class AdService : IAdService
{
    // סטטוסים (חייבים להיות זהים ל-"Submitted" שקבוע ב-AdRepository)
    private const string SubmittedStatus = "Submitted";
    private const string ApprovedStatus = "Approved";
    private const string RejectedStatus = "Rejected";

    // סוגי לקוח בטבלת התעריפים (PriceRates.CustomerType)
    private const string RegularCustomerType = "Regular";    // לקוח קבוע
    private const string StandardCustomerType = "Standard";  // כל השאר

    // תפקיד המנהלת בטבלת Users
    private const string ManagerRole = "Manager";

    // סוגי התראות
    private const string AdSubmittedNotification = "AdSubmitted";
    private const string AdApprovedNotification = "AdApproved";
    private const string AdRejectedNotification = "AdRejected";

    private readonly IAdRepository _ads;
    private readonly ICustomerProfileRepository _customers;
    private readonly IAdStatusHistoryRepository _history;
    private readonly IThreadRepository _threads;
    private readonly IMessageRepository _messages;
    private readonly IUserRepository _users;
    private readonly IPriceRateService _priceService;
    private readonly INotificationService _notifications;
    private readonly IFileService _files;
    private readonly IMapper _mapper;

    public AdService(
        IAdRepository ads,
        ICustomerProfileRepository customers,
        IAdStatusHistoryRepository history,
        IThreadRepository threads,
        IMessageRepository messages,
        IUserRepository users,
        IPriceRateService priceService,
        INotificationService notifications,
        IFileService files,
        IMapper mapper)
    {
        _ads = ads;
        _customers = customers;
        _history = history;
        _threads = threads;
        _messages = messages;
        _users = users;
        _priceService = priceService;
        _notifications = notifications;
        _files = files;
        _mapper = mapper;
    }

    // ---------- שליפות ----------

    public async Task<List<AdDto>> GetAllAsync()
        => _mapper.Map<List<AdDto>>(await _ads.GetAllAsync());

    public async Task<AdDto?> GetByIdAsync(int id)
    {
        var ad = await _ads.GetByIdAsync(id);
        return ad == null ? null : _mapper.Map<AdDto>(ad);
    }

    public async Task<List<AdDto>> GetByCustomerIdAsync(int customerId)
        => _mapper.Map<List<AdDto>>(await _ads.GetByCustomerIdAsync(customerId));

    public async Task<List<AdDto>> GetByStatusAsync(string status)
        => _mapper.Map<List<AdDto>>(await _ads.GetByStatusAsync(status));

    public async Task<List<AdDto>> GetByCustomerAndStatusAsync(int customerId, string status)
        => _mapper.Map<List<AdDto>>(await _ads.GetByCustomerAndStatusAsync(customerId, status));

    // ---------- חישוב מחיר (בלי לשמור כלום) ----------

    public async Task<AdPriceResultDto?> CalculatePriceAsync(AdPriceRequestDto dto)
    {
        var customer = await _customers.GetByIdAsync(dto.CustomerId);
        if (customer == null) return null;

        var price = await _priceService.CalculatePriceAsync(
            dto.SizeId, dto.PlacementId, CustomerTypeOf(customer), DateTime.UtcNow);

        return new AdPriceResultDto { Price = price };
    }

    // ---------- הגשה ----------

    // המחיר מחושב בשרת ולא מגיע מהלקוח
    public async Task<AdDto> SubmitAsync(AdPostDto dto)
    {
        var customer = await GetCustomerOrThrowAsync(dto.CustomerId);
        var price = await GetPriceOrThrowAsync(customer, dto.SizeId, dto.PreferredPlacementId);

        var ad = _mapper.Map<Ad>(dto);
        ad.ActualPrice = price;

        var created = await _ads.SubmitAsync(ad);   // Track ו-Status נקבעים ב-Repository

        await _history.LogChangeAsync(created.AdId, string.Empty, SubmittedStatus, customer.UserId);
        await _threads.CreateAdThreadAsync(customer.CustomerId, created.AdId);
        await NotifyManagersAsync(AdSubmittedNotification, created.AdId);

        return (await GetDtoAsync(created.AdId))!;
    }

    // הגשה מחדש: מודעה חדשה שמעתיקה את הקודמת, עם מחיר מחושב מחדש
    public async Task<AdDto?> ResubmitAsync(int sourceAdId)
    {
        var source = await _ads.GetByIdAsync(sourceAdId);
        if (source == null) return null;
        if (source.CustomerId == null)
            throw new BusinessRuleException("אי אפשר להגיש מחדש מודעת מילוי.");

        var customer = await GetCustomerOrThrowAsync(source.CustomerId.Value);
        var price = await GetPriceOrThrowAsync(customer, source.SizeId, source.PreferredPlacementId);

        var created = await _ads.ResubmitAsync(sourceAdId);
        if (created == null) return null;

        await _ads.SetActualPriceAsync(created.AdId, price);
        await _history.LogChangeAsync(created.AdId, string.Empty, SubmittedStatus, customer.UserId);
        await _threads.CreateAdThreadAsync(customer.CustomerId, created.AdId);
        await NotifyManagersAsync(AdSubmittedNotification, created.AdId);

        return await GetDtoAsync(created.AdId);
    }

    // עריכה מותרת רק כל עוד המודעה "הוגשה", והמחיר מחושב מחדש
    public async Task<bool> UpdateAsync(int id, AdUpdateDto dto)
    {
        var existing = await _ads.GetByIdAsync(id);
        if (existing == null) return false;

        if (existing.Status != SubmittedStatus)
            throw new BusinessRuleException("אפשר לערוך מודעה רק כל עוד היא בסטטוס 'הוגשה'.");
        if (existing.CustomerId == null)
            throw new BusinessRuleException("אי אפשר לערוך מודעת מילוי כאן.");

        var customer = await GetCustomerOrThrowAsync(existing.CustomerId.Value);
        var price = await GetPriceOrThrowAsync(customer, dto.SizeId, dto.PreferredPlacementId);

        _mapper.Map(dto, existing);
        existing.ActualPrice = price;

        var updated = await _ads.UpdateAsync(existing);
        return updated != null;
    }

    // ---------- פעולות המנהלת ----------

    public async Task<AdDto?> ApproveAsync(int adId, int changedBy)
    {
        var ad = await _ads.GetByIdAsync(adId);
        if (ad == null) return null;
        if (ad.Status != SubmittedStatus)
            throw new BusinessRuleException("אפשר לאשר רק מודעה בסטטוס 'הוגשה'.");

        var oldStatus = ad.Status;
        await _ads.UpdateStatusAsync(adId, ApprovedStatus);
        await _history.LogChangeAsync(adId, oldStatus, ApprovedStatus, changedBy);
        await NotifyCustomerAsync(ad, AdApprovedNotification);

        return await GetDtoAsync(adId);
    }

    // דחייה עם הערה: ההערה נשלחת ללקוח כהודעה בשרשור המודעה
    public async Task<AdDto?> RejectAsync(int adId, AdRejectDto dto, int changedBy)
    {
        var ad = await _ads.GetByIdAsync(adId);
        if (ad == null) return null;
        if (ad.Status != SubmittedStatus)
            throw new BusinessRuleException("אפשר לדחות רק מודעה בסטטוס 'הוגשה'.");

        var oldStatus = ad.Status;
        await _ads.UpdateStatusAsync(adId, RejectedStatus);
        await _history.LogChangeAsync(adId, oldStatus, RejectedStatus, changedBy);

        var thread = await _threads.GetByAdIdAsync(adId);
        if (thread == null && ad.CustomerId != null)
            thread = await _threads.CreateAdThreadAsync(ad.CustomerId.Value, adId);

        if (thread != null)
        {
            await _messages.AddAsync(new Message
            {
                ThreadId = thread.ThreadId,
                SenderId = changedBy,
                Body = dto.Reason
            });
        }

        await NotifyCustomerAsync(ad, AdRejectedNotification);

        return await GetDtoAsync(adId);
    }

    public async Task<bool> DeleteAsync(int id)
        => await _ads.DeleteAsync(id);

    // ---------- מודעה עם תמונה ----------

    // הבדיקות (תמונה, לקוח, מחיר) קורות לפני כל כתיבה. אחרי יצירת המודעה התמונה נשמרת כקובץ שלה
    public async Task<AdWithImageDto> SubmitWithImageAsync(AdPostDto dto, ImageUpload image)
    {
        var validated = await ImageValidator.ValidateAsync(image);
        await using var content = validated.Content;

        var customer = await GetCustomerOrThrowAsync(dto.CustomerId);
        var created = await SubmitAsync(dto);

        await _files.UploadAsync(new FilePostDto
        {
            UploadedBy = customer.UserId,
            AdId = created.AdId,
            FileName = Path.GetFileName(image.FileName),
            MimeType = validated.MimeType,
            Size = content.Length
        }, content);

        return (await GetWithImageByIdAsync(created.AdId))!;
    }

    public async Task<AdWithImageDto?> GetWithImageByIdAsync(int id)
    {
        var ad = await _ads.GetByIdAsync(id);
        return ad == null ? null : _mapper.Map<AdWithImageDto>(ad);
    }

    // ---------- עזרים פרטיים ----------

    private static string CustomerTypeOf(CustomerProfile customer)
        => customer.IsRegular ? RegularCustomerType : StandardCustomerType;

    private async Task<CustomerProfile> GetCustomerOrThrowAsync(int customerId)
    {
        var customer = await _customers.GetByIdAsync(customerId);
        return customer ?? throw new BusinessRuleException("הלקוח לא נמצא.");
    }

    private async Task<decimal> GetPriceOrThrowAsync(CustomerProfile customer, int sizeId, int? placementId)
    {
        if (placementId == null)
            throw new BusinessRuleException("יש לבחור מיקום מועדף כדי לחשב מחיר.");

        var price = await _priceService.CalculatePriceAsync(
            sizeId, placementId.Value, CustomerTypeOf(customer), DateTime.UtcNow);

        return price ?? throw new BusinessRuleException("לא נמצא תעריף תקף לגודל ולמיקום שנבחרו.");
    }

    // התראה לכל המנהלות
    private async Task NotifyManagersAsync(string type, int relatedId)
    {
        var users = await _users.GetAllAsync();
        foreach (var manager in users.Where(u => u.Role == ManagerRole))
        {
            await _notifications.AddAsync(new NotificationPostDto
            {
                UserId = manager.UserId,
                Type = type,
                RelatedId = relatedId
            });
        }
    }

    // התראה ללקוח שבעל המודעה
    private async Task NotifyCustomerAsync(Ad ad, string type)
    {
        if (ad.CustomerId == null) return;

        var customer = await _customers.GetByIdAsync(ad.CustomerId.Value);
        if (customer == null) return;

        await _notifications.AddAsync(new NotificationPostDto
        {
            UserId = customer.UserId,
            Type = type,
            RelatedId = ad.AdId
        });
    }

    // שליפה מחדש כדי שיהיו טעונים הגודל, המיקום והלקוח
    private async Task<AdDto?> GetDtoAsync(int adId)
    {
        var ad = await _ads.GetByIdAsync(adId);
        return ad == null ? null : _mapper.Map<AdDto>(ad);
    }
}