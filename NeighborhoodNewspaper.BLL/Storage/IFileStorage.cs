namespace NeighborhoodNewspaper.BLL.Storage;

public record StoredFile(string StoredName, long Size);

// מסתיר איפה הקבצים נשמרים. היום: דיסק מקומי. בהמשך: ענן
public interface IFileStorage
{
    // שומר את התוכן ומחזיר את המפתח (שם אקראי) ואת הגודל שנשמר בפועל
    Task<StoredFile> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default);

    // מחזיר null אם הקובץ לא קיים
    Task<Stream?> OpenReadAsync(string storedName);

    Task DeleteAsync(string storedName);
}