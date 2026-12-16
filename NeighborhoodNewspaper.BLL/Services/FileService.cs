using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Services;

public class FileService : IFileService
{
    // סוגי קבצים וגודל מקסימלי טרם נקבעו בסיכום [פתוח #16]. כרגע 10MB
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private static readonly string StorageRoot =
        Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

    private readonly IFileRepository _files;
    private readonly IUserRepository _users;
    private readonly IAdRepository _ads;
    private readonly IMessageRepository _messages;
    private readonly IMapper _mapper;

    public FileService(
        IFileRepository files,
        IUserRepository users,
        IAdRepository ads,
        IMessageRepository messages,
        IMapper mapper)
    {
        _files = files;
        _users = users;
        _ads = ads;
        _messages = messages;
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

    // העלאה: שמירת הקובץ בדיסק ואז רשומה ב-DB. אם ה-DB נכשל, הקובץ נמחק
    public async Task<FileDto> UploadAsync(FilePostDto dto, Stream content)
    {
        if ((dto.AdId == null) == (dto.MessageId == null))
            throw new BusinessRuleException("יש לציין מודעה או הודעה, אחת בלבד.");
        if (dto.Size > MaxFileSizeBytes)
            throw new BusinessRuleException("הקובץ גדול מהמותר (10MB).");
        if (await _users.GetByIdAsync(dto.UploadedBy) == null)
            throw new BusinessRuleException("המשתמש לא נמצא.");
        if (dto.AdId != null && await _ads.GetByIdAsync(dto.AdId.Value) == null)
            throw new BusinessRuleException("המודעה לא נמצאה.");
        if (dto.MessageId != null && await _messages.GetByIdAsync(dto.MessageId.Value) == null)
            throw new BusinessRuleException("ההודעה לא נמצאה.");

        Directory.CreateDirectory(StorageRoot);

        var cleanName = Path.GetFileName(dto.FileName);
        var storedName = $"{Guid.NewGuid():N}{Path.GetExtension(cleanName)}";
        var fullPath = Path.Combine(StorageRoot, storedName);

        long written;
        await using (var target = File.Create(fullPath))
        {
            await content.CopyToAsync(target);
            written = target.Length;
        }

        if (written > MaxFileSizeBytes)
        {
            File.Delete(fullPath);
            throw new BusinessRuleException("הקובץ גדול מהמותר (10MB).");
        }

        var record = _mapper.Map<FileRecord>(dto);
        record.FileName = cleanName;
        record.Path = storedName;
        record.Size = written;

        FileRecord created;
        try
        {
            created = dto.AdId != null
                ? await _files.UploadForAdAsync(record, dto.AdId.Value)
                : await _files.UploadForMessageAsync(record, dto.MessageId!.Value);
        }
        catch
        {
            File.Delete(fullPath);
            throw;
        }

        var full = await _files.GetByIdAsync(created.FileId);
        return _mapper.Map<FileDto>(full);
    }

    public async Task<FileContent?> DownloadAsync(int id)
    {
        var record = await _files.GetByIdAsync(id);
        if (record == null) return null;

        var fullPath = Path.Combine(StorageRoot, Path.GetFileName(record.Path));
        if (!File.Exists(fullPath)) return null;

        return new FileContent(File.OpenRead(fullPath), record.FileName, record.MimeType);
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

        try
        {
            var fullPath = Path.Combine(StorageRoot, Path.GetFileName(storedName));
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
        catch (IOException)
        {
            // הרשומה כבר נמחקה. קובץ יתום בדיסק לא מפיל את הפעולה
        }

        return true;
    }
}