using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class ThreadServiceTests
{
    private static ThreadService Create(Mock<IThreadRepository> threads, Mock<ICustomerProfileRepository> customers, Mock<IAdRepository> ads, Mock<IMapper>? mapper = null)
        => new(threads.Object, customers.Object, ads.Object, (mapper ?? new()).Object);

    [Fact]
    public async Task AddAsync_WhenCustomerMissing_Throws()
    {
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(c => c.GetByIdAsync(1)).ReturnsAsync((CustomerProfile?)null);
        var threads = new Mock<IThreadRepository>();
        await Assert.ThrowsAsync<BusinessRuleException>(() => Create(threads, customers, new()).AddAsync(new ThreadPostDto { CustomerId = 1 }));
        threads.Verify(t => t.GetOrCreateGeneralThreadAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_WhenAdBelongsToAnotherCustomer_Throws()
    {
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(c => c.GetByIdAsync(1)).ReturnsAsync(new CustomerProfile { CustomerId = 1 });
        var ads = new Mock<IAdRepository>();
        ads.Setup(a => a.GetByIdAsync(2)).ReturnsAsync(new Ad { AdId = 2, CustomerId = 9 });
        var service = Create(new(), customers, ads);
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.AddAsync(new ThreadPostDto { CustomerId = 1, AdId = 2 }));
    }

    [Fact]
    public async Task AddAsync_WhenAdThreadExists_ReturnsExistingWithoutCreating()
    {
        var customers = new Mock<ICustomerProfileRepository>();
        customers.Setup(c => c.GetByIdAsync(1)).ReturnsAsync(new CustomerProfile { CustomerId = 1 });
        var ads = new Mock<IAdRepository>();
        ads.Setup(a => a.GetByIdAsync(2)).ReturnsAsync(new Ad { AdId = 2, CustomerId = 1 });
        var threads = new Mock<IThreadRepository>();
        var existing = new MessageThread { ThreadId = 5, AdId = 2 };
        threads.Setup(t => t.GetByAdIdAsync(2)).ReturnsAsync(existing);
        threads.Setup(t => t.GetByIdAsync(5)).ReturnsAsync(existing);
        var expected = new ThreadDto { ThreadId = 5 };
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<ThreadDto>(existing)).Returns(expected);

        var result = await Create(threads, customers, ads, mapper).AddAsync(new ThreadPostDto { CustomerId = 1, AdId = 2 });

        Assert.Same(expected, result);
        threads.Verify(t => t.CreateAdThreadAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }
}
