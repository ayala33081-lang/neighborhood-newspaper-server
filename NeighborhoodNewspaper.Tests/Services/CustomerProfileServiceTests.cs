using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class CustomerProfileServiceTests
{
    [Fact]
    public async Task AddAsync_WhenUserAlreadyHasProfile_ThrowsAndDoesNotAdd()
    {
        var repository = new Mock<ICustomerProfileRepository>();
        repository.Setup(r => r.GetByUserIdAsync(4)).ReturnsAsync(new CustomerProfile { UserId = 4 });
        var service = new CustomerProfileService(repository.Object, new Mock<IFileService>().Object, new Mock<IMapper>().Object);

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.AddAsync(new CustomerProfilePostDto { UserId = 4 }));
        repository.Verify(r => r.AddAsync(It.IsAny<CustomerProfile>()), Times.Never);
    }

    [Fact]
    public async Task SetRegularAsync_WhenProfileExists_ReturnsMappedProfile()
    {
        var repository = new Mock<ICustomerProfileRepository>();
        var profile = new CustomerProfile { CustomerId = 2, IsRegular = true };
        repository.Setup(r => r.SetRegularAsync(2, true)).ReturnsAsync(profile);
        var expected = new CustomerProfileDto { CustomerId = 2, IsRegular = true };
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map<CustomerProfileDto>(profile)).Returns(expected);
        var service = new CustomerProfileService(repository.Object, new Mock<IFileService>().Object, mapper.Object);

        Assert.Same(expected, await service.SetRegularAsync(2, true));
    }

    [Fact]
    public async Task SetRegularAsync_WhenProfileMissing_ReturnsNull()
    {
        var repository = new Mock<ICustomerProfileRepository>();
        repository.Setup(r => r.SetRegularAsync(2, false)).ReturnsAsync((CustomerProfile?)null);
        var service = new CustomerProfileService(repository.Object, new Mock<IFileService>().Object, new Mock<IMapper>().Object);

        Assert.Null(await service.SetRegularAsync(2, false));
    }
}