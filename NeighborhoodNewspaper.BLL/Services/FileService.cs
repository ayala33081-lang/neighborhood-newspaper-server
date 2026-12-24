using AutoMapper;
using NeighborhoodNewspaper.BLL.Storage;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class FileService : IFileService
{
    // סוגי קבצים וגודל מקסימלי טרם נקבעו בסיכום [פתוח #16]. כרגע 10MB
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private readonly IFileRepository _files;
    private readonly IUserRepository _users;
    private readonly IAdRepository _ads;
    private readonly IMessageRepository _messages;
    private readonly IFileStorage _storage;
    private readonly IMapper _mapper;

    public FileService(
        IFileRepository files,
        IUserRepository users,
        IAdRepository ads,
        IMessageRepository messages,
        IFileStorage storage,
        IMapper mapper)
    {
        _files = files;
        _users = users;
        _ads = ads;
        _messages = messages;
        _storage = storage;
        _mapper = mapper;
    }

    public async Task<List<FileDto>> GetAllAsync()
        => _mapper.Map<List<FileDto>>(await _files.GetAllAsync());

    public async Task<FileDto?> GetByIdAsync(int id)
    {
        var file = await _files.GetByIdAsync(id);
        return file == null ? null : _mapper.Map<FileDto>(file);
    }

    public async Task<List<FileDto>> GetByAdIdAsync(int adId)
        => _mapper.Map<List<FileDto>>(await _files.GetByAdIdAsync(adId));

    public async Task<List<FileDto>> GetByMessageIdAsync(int messageId)
        => _mapper.Map<List<FileDto>>(await _files.GetByMessageIdAsync(messageId));

    // קובץ של מודעה או של הודעה (בדיוק אחד מהם)
    public async Task<FileDto> UploadAsync(FilePostDto dto, Stream content)
    {
        if ((dto.AdId == null) == (dto.MessageId == null))
            throw new BusinessRuleException("יש לציין מודעה או הודעה, אחת בלבד.");

        await ValidateCommonAsync(dto);

        if (dto.AdId != null && await _ads.GetByIdAsync(dto.AdId.Value) == null)
            throw new BusinessRuleException("המודעה לא נמצאה.");
        if (dto.MessageId != null && await _messages.GetByIdAsync(dto.MessageId.Value) == null)
            throw new BusinessRuleException("ההודעה לא נמצאה.");

        return await StoreAsync(dto, content, record => dto.AdId != null
            ? _files.UploadForAdAsync(record, dto.AdId.Value)
            : _files.UploadForMessageAsync(record, dto.MessageId!.Value));
    }

    // קובץ שלא שייך למודעה או להודעה (למשל לוגו של עסק). הבעלים שומר את המפתח שלו
    public async Task<FileDto> UploadUnattachedAsync(FilePostDto dto, Stream content)
    {
        if (dto.AdId != null || dto.MessageId != null)
            throw new BusinessRuleException("קובץ כזה לא יכול להיות משויך למודעה או להודעה.");

        await ValidateCommonAsync(dto);

        return await StoreAsync(dto, content, record => _files.AddAsync(record));
    }

    public async Task<FileContent?> DownloadAsync(int id)
    {
        var record = await _files.GetByIdAsync(id);
        if (record == null) return null;

        var stream = await _storage.OpenReadAsync(record.Path);
        return stream == null ? null : new FileContent(stream, record.FileName, record.MimeType);
    }

    // שינוי שם הקובץ בלבד
    public async Task<bool> UpdateAsync(int id, FileUpdateDto dto)
    {
        var existing = await _files.GetByIdAsync(id);
        if (existing == null) return false;

        existing.FileName = Path.GetFileName(dto.FileName);
        var updated = await _files.UpdateAsync(existing);
        return updated != null;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var record = await _files.GetByIdAsync(id);
        if (record == null) return false;

        var storedName = record.Path;
        var deleted = await _files.DeleteAsync(id);
        if (!deleted) return false;

        await _storage.DeleteAsync(storedName);
        return true;
    }

    // ---------- עזרים פרטיים ----------

    private async Task ValidateCommonAsync(FilePostDto dto)
    {
        if (dto.Size > MaxFileSizeBytes)
            throw new BusinessRuleException("הקובץ גדול מהמותר (10MB).");
        if (await _users.GetByIdAsync(dto.UploadedBy) == null)
            throw new BusinessRuleException("המשתמש לא נמצא.");
    }

    // שמירה באחסון ואז רשומה ב-DB. אם ה-DB נכשל, הקובץ נמחק מהאחסון
    private async Task<FileDto> StoreAsync(FilePostDto dto, Stream content, Func<FileRecord, Task<FileRecord>> persist)
    {
        var cleanName = Path.GetFileName(dto.FileName);
        var saved = await _storage.SaveAsync(content, Path.GetExtension(cleanName));

        if (saved.Size > MaxFileSizeBytes)
        {
            await _storage.DeleteAsync(saved.StoredName);
            throw new BusinessRuleException("הקובץ גדול מהמותר (10MB).");
        }

        var record = _mapper.Map<FileRecord>(dto);
        record.FileName = cleanName;
        record.Path = saved.StoredName;   // המפתח באחסון, לא נתיב מלא
        record.Size = saved.Size;

        FileRecord created;
        try
        {
            created = await persist(record);
        }
        catch
        {
            await _storage.DeleteAsync(saved.StoredName);
            throw;
        }

        var full = await _files.GetByIdAsync(created.FileId);
        return _mapper.Map<FileDto>(full);
    }
}