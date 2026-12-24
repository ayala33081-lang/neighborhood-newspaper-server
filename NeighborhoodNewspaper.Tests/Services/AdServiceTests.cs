using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class AdServiceTests
{
    private static AdService Create(
        Mock<IAdRepository> ads,
        Mock<ICustomerProfileRepository> customers,
        Mock<IAdStatusHistoryRepository>? history = null,
        Mock<IThreadRepository>? threads = null,
        Mock<IMessageRepository>? messages = null,
        Mock<IUserRepository>? users = null,
        Mock<IPriceRateService>? prices = null,
        Mock<INotificationService>? notifications = null,
        Mock<IMapper>? mapper = null)
        => new(ads.Object, customers.Object, (history ?? new()).Object, (threads ?? new()).Object,
            (messages ?? new()).Object, (users ?? new()).Object, (prices ?? new()).Object,
            (notifications ?? new()).Object, new Mock<IFileService>().Object, (mapper ?? new()).Object);

    [Fact]
    public async Task SubmitAsync_WhenCustomerMissing_Throws()
    {
        var ads = new Mock<IAdRepository>();
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((CustomerProfile?)null);
        var service = Create(ads, customers);
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SubmitAsync(new AdPostDto { CustomerId = 1 }));
        ads.Verify(r => r.SubmitAsync(It.IsAny<Ad>()), Times.Never);
    }

    [Fact]
    public async Task SubmitAsync_WhenPlacementMissing_Throws()
    {
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new CustomerProfile { CustomerId = 1 });
        var service = Create(new(), customers);
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SubmitAsync(new AdPostDto { CustomerId = 1 }));
    }

    [Fact]
    public async Task SubmitAsync_WhenPriceMissing_Throws()
    {
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new CustomerProfile { CustomerId = 1 });
        var prices = new Mock<IPriceRateService>();
        prices.Setup(p => p.CalculatePriceAsync(2, 3, "Standard", It.IsAny<DateTime>())).ReturnsAsync((decimal?)null);
        var service = Create(new(), customers, prices: prices);
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.SubmitAsync(new AdPostDto { CustomerId = 1, SizeId = 2, PreferredPlacementId = 3 }));
    }

    [Fact]
    public async Task SubmitAsync_RegularCustomer_CalculatesAndNotifiesManagers()
    {
        var ads = new Mock<IAdRepository>();
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new CustomerProfile { CustomerId = 1, UserId = 10, IsRegular = true });
        var prices = new Mock<IPriceRateService>();
        prices.Setup(p => p.CalculatePriceAsync(2, 3, "Regular", It.IsAny<DateTime>())).ReturnsAsync(25m);
        var created = new Ad { AdId = 8, ActualPrice = 25m };
        ads.Setup(r => r.SubmitAsync(It.IsAny<Ad>())).ReturnsAsync(created);
        ads.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(created);
        var users = new Mock<IUserRepository>();
        users.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User> { new() { UserId = 20, Role = "Manager" }, new() { UserId = 21, Role = "Customer" } });
        var notifications = new Mock<INotificationService>();
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<Ad>(It.IsAny<AdPostDto>())).Returns(new Ad());
        mapper.Setup(m => m.Map<AdDto>(created)).Returns(new AdDto { AdId = 8 });
        var history = new Mock<IAdStatusHistoryRepository>();
        var threads = new Mock<IThreadRepository>();
        var service = Create(ads, customers, history, threads, users: users, prices: prices, notifications: notifications, mapper: mapper);

        var result = await service.SubmitAsync(new AdPostDto { CustomerId = 1, SizeId = 2, PreferredPlacementId = 3 });

        Assert.Equal(8, result.AdId);
        prices.Verify(p => p.CalculatePriceAsync(2, 3, "Regular", It.IsAny<DateTime>()), Times.Once);
        history.Verify(h => h.LogChangeAsync(8, "", "Submitted", 10), Times.Once);
        threads.Verify(t => t.CreateAdThreadAsync(1, 8), Times.Once);
        notifications.Verify(n => n.AddAsync(It.Is<NotificationPostDto>(x => x.UserId == 20 && x.Type == "AdSubmitted")), Times.Once);
        notifications.Verify(n => n.AddAsync(It.Is<NotificationPostDto>(x => x.UserId == 21)), Times.Never);
    }

    [Fact]
    public async Task CalculatePriceAsync_WhenCustomerMissing_ReturnsNull()
    {
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(r => r.GetByIdAsync(9)).ReturnsAsync((CustomerProfile?)null);
        var service = Create(new(), customers);
        Assert.Null(await service.CalculatePriceAsync(new AdPriceRequestDto { CustomerId = 9 }));
    }

    [Fact]
    public async Task UpdateAsync_WhenStatusIsNotSubmitted_Throws()
    {
        var ads = new Mock<IAdRepository>();
        ads.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Ad { AdId = 1, Status = "Approved" });
        var service = Create(ads, new());
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.UpdateAsync(1, new AdUpdateDto()));
        ads.Verify(r => r.UpdateAsync(It.IsAny<Ad>()), Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_WhenStatusIsNotSubmitted_Throws()
    {
        var ads = new Mock<IAdRepository>();
        ads.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Ad { AdId = 1, Status = "Rejected" });
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(ads, new()).ApproveAsync(1, 2));
        ads.Verify(r => r.UpdateStatusAsync(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RejectAsync_WhenSubmitted_LogsNotifiesAndPostsReason()
    {
        var ads = new Mock<IAdRepository>();
        var ad = new Ad { AdId = 1, Status = "Submitted", CustomerId = 3 };
        ads.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(ad);
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new CustomerProfile { CustomerId = 3, UserId = 30 });
        var threads = new Mock<IThreadRepository>();
        threads.Setup(r => r.GetByAdIdAsync(1)).ReturnsAsync(new MessageThread { ThreadId = 4 });
        var messages = new Mock<IMessageRepository>();
        var history = new Mock<IAdStatusHistoryRepository>();
        var notifications = new Mock<INotificationService>();
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<AdDto>(ad)).Returns(new AdDto { AdId = 1 });
        var service = Create(ads, customers, history, threads, messages, notifications: notifications, mapper: mapper);

        await service.RejectAsync(1, new AdRejectDto { Reason = "Needs changes" }, 40);

        ads.Verify(r => r.UpdateStatusAsync(1, "Rejected"), Times.Once);
        history.Verify(h => h.LogChangeAsync(1, "Submitted", "Rejected", 40), Times.Once);
        messages.Verify(m => m.AddAsync(It.Is<Message>(x => x.ThreadId == 4 && x.SenderId == 40 && x.Body == "Needs changes")), Times.Once);
        notifications.Verify(n => n.AddAsync(It.Is<NotificationPostDto>(x => x.UserId == 30 && x.Type == "AdRejected")), Times.Once);
    }

    [Fact]
    public async Task ResubmitAsync_WhenCustomerMissing_Throws()
    {
        var ads = new Mock<IAdRepository>();
        ads.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Ad { AdId = 1 });
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(ads, new()).ResubmitAsync(1));
    }
}