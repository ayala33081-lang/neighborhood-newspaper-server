using AutoMapper;
using Moq;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Services;

public class UserServiceTests
{
    [Fact]
    public async Task CreateCustomerAsync_WhenGoogleIdAlreadyExists_ThrowsAndDoesNotCreate()
    {
        // Arrange
        var repository = new Mock<IUserRepository>();
        repository.Setup(r => r.GetByGoogleIdAsync("g-1"))
                  .ReturnsAsync(new User { UserId = 1, GoogleId = "g-1" });
        var mapper = new Mock<IMapper>();
        var service = new UserService(repository.Object, mapper.Object);

        var dto = new UserPostDto { GoogleId = "g-1", Email = "dana@test.com", FullName = "Dana" };

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateCustomerAsync(dto));
        repository.Verify(r => r.CreateCustomerAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task CreateCustomerAsync_WhenEmailAlreadyExists_ThrowsAndDoesNotCreate()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(r => r.GetByEmailAsync("dana@test.com")).ReturnsAsync(new User { UserId = 1 });
        var service = new UserService(repository.Object, new Mock<IMapper>().Object);

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateCustomerAsync(new UserPostDto { GoogleId = "new", Email = "dana@test.com" }));
        repository.Verify(r => r.CreateCustomerAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenUserMissing_ReturnsFalseWithoutMapping()
    {
        var repository = new Mock<IUserRepository>();
        repository.Setup(r => r.GetByIdAsync(9)).ReturnsAsync((User?)null);
        var mapper = new Mock<IMapper>();
        var service = new UserService(repository.Object, mapper.Object);

        var result = await service.UpdateAsync(9, new UserUpdateDto { Email = "new" });

        Assert.False(result);
        mapper.Verify(m => m.Map(It.IsAny<UserUpdateDto>(), It.IsAny<User>()), Times.Never);
        repository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenUserExists_DoesNotChangeRole()
    {
        var repository = new Mock<IUserRepository>();
        var existing = new User { UserId = 1, Role = "Customer" };
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        repository.Setup(r => r.UpdateAsync(existing)).ReturnsAsync(existing);
        var mapper = new Mock<IMapper>();
        mapper.Setup(m => m.Map(It.IsAny<UserUpdateDto>(), existing)).Callback<UserUpdateDto, User>((_, user) => user.Email = "updated");
        var service = new UserService(repository.Object, mapper.Object);

        Assert.True(await service.UpdateAsync(1, new UserUpdateDto { Email = "updated" }));
        Assert.Equal("Customer", existing.Role);
    }
}