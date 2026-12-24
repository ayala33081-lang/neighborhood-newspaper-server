namespace NeighborhoodNewspaper.BLL.Services;

public record ValidatedImage(MemoryStream Content, string MimeType);

public static class ImageValidator
{
    public const long MaxBytes = 5 * 1024 * 1024;

    // "חתימה" שמופיעה בתחילת כל קובץ של הסוג
    private static readonly byte[] PngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
    private static readonly byte[] JpegSignature = { 0xFF, 0xD8, 0xFF };

    public static async Task<ValidatedImage> ValidateAsync(ImageUpload image)
    {
        var extension = Path.GetExtension(Path.GetFileName(image.FileName)).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png"))
            throw new BusinessRuleException("מותר להעלות רק תמונות מסוג JPG או PNG.");

        // קוראים לכל היותר 5MB. לא סומכים על הגודל שהלקוח הצהיר עליו
        var buffer = new MemoryStream();
        var chunk = new byte[81920];
        int read;
        while ((read = await image.Content.ReadAsync(chunk)) > 0)
        {
            buffer.Write(chunk, 0, read);
            if (buffer.Length > MaxBytes)
                throw new BusinessRuleException("התמונה גדולה מהמותר (5MB).");
        }

        if (buffer.Length == 0)
            throw new BusinessRuleException("הקובץ ריק.");

        // הסוג האמיתי נקבע לפי תוכן הקובץ, לא לפי הסיומת ולא לפי ה-ContentType
        var bytes = buffer.GetBuffer();
        string mime;
        if (StartsWith(bytes, buffer.Length, PngSignature)) mime = "image/png";
        else if (StartsWith(bytes, buffer.Length, JpegSignature)) mime = "image/jpeg";
        else throw new BusinessRuleException("הקובץ אינו תמונה תקינה (JPG או PNG).");

        var extensionMatches = mime == "image/png"
            ? extension == ".png"
            : extension is ".jpg" or ".jpeg";
        if (!extensionMatches)
            throw new BusinessRuleException("סיומת הקובץ אינה תואמת לתוכן שלו.");

        buffer.Position = 0;
        return new ValidatedImage(buffer, mime);
    }

    private static bool StartsWith(byte[] data, long length, byte[] signature)
    {
        if (length < signature.Length) return false;
        for (var i = 0; i < signature.Length; i++)
            if (data[i] != signature[i]) return false;
        return true;
    }
}