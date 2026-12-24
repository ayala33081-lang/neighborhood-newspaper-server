using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.BLL.Storage;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class FileServiceTests
{
    private static FileService Create(Mock<IUserRepository>? users = null, Mock<IAdRepository>? ads = null, Mock<IMessageRepository>? messages = null)
        => new(new Mock<IFileRepository>().Object, (users ?? new()).Object, (ads ?? new()).Object, (messages ?? new()).Object, new Mock<IFileStorage>().Object, new Mock<IMapper>().Object);

    [Fact]
    public async Task UploadAsync_WhenBothTargetsSet_ThrowsBeforeValidation()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create().UploadAsync(new FilePostDto { AdId = 1, MessageId = 2 }, Stream.Null));
    }

    [Fact]
    public async Task UploadAsync_WhenNeitherTargetSet_ThrowsBeforeValidation()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create().UploadAsync(new FilePostDto(), Stream.Null));
    }

    [Fact]
    public async Task UploadAsync_WhenSizeExceedsLimit_ThrowsBeforeDiskAccess()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create().UploadAsync(new FilePostDto { AdId = 1, Size = 10 * 1024 * 1024 + 1 }, Stream.Null));
    }

    [Fact]
    public async Task UploadAsync_WhenUserMissing_ThrowsBeforeDiskAccess()
    {
        var users = new Mock<IUserRepository>();
        users.Setup(u => u.GetByIdAsync(7)).ReturnsAsync((User?)null);
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(users).UploadAsync(new FilePostDto { UploadedBy = 7, AdId = 1 }, Stream.Null));
    }

    [Fact]
    public async Task UploadAsync_WhenAdMissing_ThrowsBeforeDiskAccess()
    {
        var users = new Mock<IUserRepository>();
        users.Setup(u => u.GetByIdAsync(7)).ReturnsAsync(new User { UserId = 7 });
        var ads = new Mock<IAdRepository>();
        ads.Setup(a => a.GetByIdAsync(1)).ReturnsAsync((Ad?)null);
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(users, ads).UploadAsync(new FilePostDto { UploadedBy = 7, AdId = 1 }, Stream.Null));
    }

    [Fact]
    public async Task UploadAsync_WhenMessageMissing_ThrowsBeforeDiskAccess()
    {
        var users = new Mock<IUserRepository>();
        users.Setup(u => u.GetByIdAsync(7)).ReturnsAsync(new User { UserId = 7 });
        var messages = new Mock<IMessageRepository>();
        messages.Setup(m => m.GetByIdAsync(2)).ReturnsAsync((Message?)null);
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(users, messages: messages).UploadAsync(new FilePostDto { UploadedBy = 7, MessageId = 2 }, Stream.Null));
    }
}