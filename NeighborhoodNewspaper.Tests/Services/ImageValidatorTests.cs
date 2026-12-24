using System.Text;
using NeighborhoodNewspaper.BLL.Services;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class ImageValidatorTests
{
    // תחילת קובץ PNG אמיתי
    private static readonly byte[] PngBytes = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00 };

    [Fact]
    public async Task ValidateAsync_WithRealPngBytes_ReturnsPngMimeType()
    {
        var upload = new ImageUpload(new MemoryStream(PngBytes), "logo.png");

        var result = await ImageValidator.ValidateAsync(upload);

        Assert.Equal("image/png", result.MimeType);
        Assert.Equal(0, result.Content.Position);
    }

    [Fact]
    public async Task ValidateAsync_TextFileRenamedToPng_ThrowsBusinessRuleException()
    {
        var fake = Encoding.UTF8.GetBytes("this is not an image");
        var upload = new ImageUpload(new MemoryStream(fake), "fake.png");

        await Assert.ThrowsAsync<BusinessRuleException>(() => ImageValidator.ValidateAsync(upload));
    }
}