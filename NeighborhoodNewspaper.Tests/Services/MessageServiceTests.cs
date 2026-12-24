using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class MessageServiceTests
{
    private static MessageService Create(Mock<IMessageRepository> messages, Mock<IThreadRepository> threads, Mock<IUserRepository> users, Mock<INotificationService> notifications, Mock<IMapper>? mapper = null)
        => new(messages.Object, threads.Object, users.Object, notifications.Object, new Mock<IFileService>().Object, (mapper ?? new()).Object);

    [Fact]
    public async Task AddAsync_WhenThreadMissing_ReturnsNullWithoutSending()
    {
        var threads = new Mock<IThreadRepository>();
        threads.Setup(t => t.GetByIdAsync(1)).ReturnsAsync((MessageThread?)null);
        var messages = new Mock<IMessageRepository>();
        var service = Create(messages, threads, new(), new());
        Assert.Null(await service.AddAsync(new MessagePostDto { ThreadId = 1, SenderId = 2 }));
        messages.Verify(m => m.AddAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_WhenSenderMissing_Throws()
    {
        var threads = new Mock<IThreadRepository>();
        threads.Setup(t => t.GetByIdAsync(1)).ReturnsAsync(new MessageThread { ThreadId = 1 });
        var users = new Mock<IUserRepository>();
        users.Setup(u => u.GetByIdAsync(2)).ReturnsAsync((User?)null);
        var messages = new Mock<IMessageRepository>();
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(messages, threads, users, new()).AddAsync(new MessagePostDto { ThreadId = 1, SenderId = 2 }));
        messages.Verify(m => m.AddAsync(It.IsAny<Message>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_WhenCustomerSends_NotifiesManagersOnly()
    {
        var threads = new Mock<IThreadRepository>();
        threads.Setup(t => t.GetByIdAsync(1)).ReturnsAsync(new MessageThread { ThreadId = 1, Customer = new CustomerProfile { UserId = 2 } });
        var users = new Mock<IUserRepository>();
        users.Setup(u => u.GetByIdAsync(2)).ReturnsAsync(new User { UserId = 2 });
        users.Setup(u => u.GetAllAsync()).ReturnsAsync(new List<User> { new() { UserId = 3, Role = "Manager" }, new() { UserId = 4, Role = "Customer" } });
        var messages = new Mock<IMessageRepository>();
        var created = new Message { MessageId = 5 };
        messages.Setup(m => m.AddAsync(It.IsAny<Message>())).ReturnsAsync(created);
        messages.Setup(m => m.GetByIdAsync(5)).ReturnsAsync(created);
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<Message>(It.IsAny<MessagePostDto>())).Returns(new Message());
        mapper.Setup(m => m.Map<MessageDto>(created)).Returns(new MessageDto { MessageId = 5 });
        var notifications = new Mock<INotificationService>();

        await Create(messages, threads, users, notifications, mapper).AddAsync(new MessagePostDto { ThreadId = 1, SenderId = 2 });

        notifications.Verify(n => n.AddAsync(It.Is<NotificationPostDto>(x => x.UserId == 3 && x.Type == "NewMessage")), Times.Once);
        notifications.Verify(n => n.AddAsync(It.Is<NotificationPostDto>(x => x.UserId == 4)), Times.Never);
    }

    [Fact]
    public async Task AddAsync_WhenManagerSends_NotifiesCustomer()
    {
        var threads = new Mock<IThreadRepository>();
        threads.Setup(t => t.GetByIdAsync(1)).ReturnsAsync(new MessageThread { ThreadId = 1, Customer = new CustomerProfile { UserId = 2 } });
        var users = new Mock<IUserRepository>();
        users.Setup(u => u.GetByIdAsync(3)).ReturnsAsync(new User { UserId = 3 });
        var messages = new Mock<IMessageRepository>();
        var created = new Message { MessageId = 5 };
        messages.Setup(m => m.AddAsync(It.IsAny<Message>())).ReturnsAsync(created);
        messages.Setup(m => m.GetByIdAsync(5)).ReturnsAsync(created);
        var notifications = new Mock<INotificationService>();
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<Message>(It.IsAny<MessagePostDto>())).Returns(new Message());
        mapper.Setup(m => m.Map<MessageDto>(created)).Returns(new MessageDto());

        await Create(messages, threads, users, notifications, mapper).AddAsync(new MessagePostDto { ThreadId = 1, SenderId = 3 });

        notifications.Verify(n => n.AddAsync(It.Is<NotificationPostDto>(x => x.UserId == 2 && x.Type == "NewMessage")), Times.Once);
    }
}