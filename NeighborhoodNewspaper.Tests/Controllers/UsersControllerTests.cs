using Moq;
using Microsoft.AspNetCore.Mvc;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class UsersControllerTests
{
    [Fact]
    public async Task GetById_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var service = new Mock<IUserService>();
        service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync((UserDto?)null);
        var controller = new UsersController(service.Object);

        // Act
        var result = await controller.GetById(5);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithUsers()
    {
        var users = new List<UserDto> { new() { UserId = 1 } };
        var service = new Mock<IUserService>(); service.Setup(s => s.GetAllAsync()).ReturnsAsync(users);
        var result = await new UsersController(service.Object).GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result); Assert.Same(users, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenFound_ReturnsOkWithUser()
    {
        var user = new UserDto { UserId = 5 }; var service = new Mock<IUserService>();
        service.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(user);
        var result = await new UsersController(service.Object).GetById(5);
        Assert.Same(user, Assert.IsType<OkObjectResult>(result.Result).Value);
    }

    [Fact]
    public async Task GetByGoogleId_WhenMissing_ReturnsNotFound()
    {
        var service = new Mock<IUserService>(); service.Setup(s => s.GetByGoogleIdAsync("g")).ReturnsAsync((UserDto?)null);
        Assert.IsType<NotFoundResult>((await new UsersController(service.Object).GetByGoogleId("g")).Result);
    }

    [Fact]
    public async Task GetByEmail_WhenFound_ReturnsOk()
    {
        var user = new UserDto { UserId = 2 }; var service = new Mock<IUserService>(); service.Setup(s => s.GetByEmailAsync("a")).ReturnsAsync(user);
        Assert.Same(user, Assert.IsType<OkObjectResult>((await new UsersController(service.Object).GetByEmail("a")).Result).Value);
    }

    [Fact]
    public async Task Post_ReturnsCreatedAtGetById()
    {
        var user = new UserDto { UserId = 3 }; var service = new Mock<IUserService>(); service.Setup(s => s.CreateCustomerAsync(It.IsAny<UserPostDto>())).ReturnsAsync(user);
        var result = Assert.IsType<CreatedAtActionResult>((await new UsersController(service.Object).Post(new())).Result);
        Assert.Equal(nameof(UsersController.GetById), result.ActionName); Assert.Equal(3, result.RouteValues!["id"]); Assert.Same(user, result.Value);
    }

    [Fact]
    public async Task Put_WhenFalse_ReturnsNotFound()
    {
        var service = new Mock<IUserService>(); service.Setup(s => s.UpdateAsync(1, It.IsAny<UserUpdateDto>())).ReturnsAsync(false);
        Assert.IsType<NotFoundResult>(await new UsersController(service.Object).Put(1, new()));
    }

    [Fact]
    public async Task Delete_WhenTrue_ReturnsNoContent()
    {
        var service = new Mock<IUserService>(); service.Setup(s => s.DeleteAsync(1)).ReturnsAsync(true);
        Assert.IsType<NoContentResult>(await new UsersController(service.Object).Delete(1));
    }
}