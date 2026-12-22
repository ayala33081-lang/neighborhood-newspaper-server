using System.Text.RegularExpressions;

namespace NeighborhoodNewspaper.BLL.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(FileStorageOptions options)
    {
        _root = Path.GetFullPath(options.RootPath);
    }

    public async Task<StoredFile> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(_root);

        // שם אקראי: אי אפשר לדרוס קבצים ואי אפשר לנחש נתיבים
        var storedName = $"{Guid.NewGuid():N}{SafeExtension(extension)}";
        var fullPath = Path.Combine(_root, storedName);

        await using var target = File.Create(fullPath);
        await content.CopyToAsync(target, cancellationToken);
        return new StoredFile(storedName, target.Length);
    }

    public Task<Stream?> OpenReadAsync(string storedName)
    {
        var fullPath = Path.Combine(_root, Path.GetFileName(storedName));
        Stream? stream = File.Exists(fullPath) ? File.OpenRead(fullPath) : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedName)
    {
        try
        {
            var fullPath = Path.Combine(_root, Path.GetFileName(storedName));
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
        catch (IOException)
        {
            // קובץ יתום בדיסק לא מפיל את הפעולה
        }
        return Task.CompletedTask;
    }

    // רק סיומת קצרה ובטוחה (.png, .jpg), אחרת בלי סיומת
    private static string SafeExtension(string? extension)
        => Regex.IsMatch(extension ?? string.Empty, @"^\.[A-Za-z0-9]{1,10}$") ? extension! : string.Empty;
}