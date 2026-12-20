using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NeighborhoodNewspaper.BLL.Mapping;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Tests.Services;

public class NotificationServiceTests
{
    private readonly Mock<INotificationRepository> _repositoryMock = new();
    private readonly NotificationService _service;

    public NotificationServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new NotificationService(_repositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingNotification_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Notification { NotificationId = 1, Type = "New" });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal("New", result!.Type);
    }

    [Fact]
    public async Task GetByIdAsync_MissingNotification_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Notification?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByUserAsync_HasNotifications_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByUserAsync(4)).ReturnsAsync(new List<Notification> { new() { UserId = 4 } });
        // Act
        var result = await _service.GetByUserAsync(4);
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetUnreadByUserAsync_NoNotifications_ReturnsEmptyList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetUnreadByUserAsync(4)).ReturnsAsync(new List<Notification>());
        // Act
        var result = await _service.GetUnreadByUserAsync(4);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task CountUnreadAsync_HasUnreadNotifications_ReturnsCount()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetUnreadByUserAsync(4)).ReturnsAsync(new List<Notification> { new(), new() });
        // Act
        var result = await _service.CountUnreadAsync(4);
        // Assert
        Assert.Equal(2, result);
    }

    [Fact]
    public async Task AddAsync_NewNotification_ForcesUnreadAndUnsent()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Notification>())).ReturnsAsync((Notification n) => n);
        // Act
        var result = await _service.AddAsync(new NotificationPostDto { UserId = 4, Type = "Alert" });
        // Assert
        Assert.False(result.IsRead);
        Assert.Null(result.EmailSentAt);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<Notification>(n => !n.IsRead && n.EmailSentAt == null)), Times.Once);
    }

    [Fact]
    public async Task MarkAsReadAsync_MissingNotification_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Notification?)null);
        // Act
        var result = await _service.MarkAsReadAsync(7);
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Notification>()), Times.Never);
    }

    [Fact]
    public async Task MarkAsReadAsync_ExistingNotification_MarksRead()
    {
        // Arrange
        var notification = new Notification { NotificationId = 7 };
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(notification);
        _repositoryMock.Setup(r => r.UpdateAsync(notification)).ReturnsAsync(true);
        // Act
        var result = await _service.MarkAsReadAsync(7);
        // Assert
        Assert.True(result);
        Assert.True(notification.IsRead);
        _repositoryMock.Verify(r => r.UpdateAsync(notification), Times.Once);
    }

    [Fact]
    public async Task MarkEmailSentAsync_MissingNotification_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((Notification?)null);
        // Act
        var result = await _service.MarkEmailSentAsync(7);
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Notification>()), Times.Never);
    }

    [Fact]
    public async Task MarkEmailSentAsync_ExistingNotification_SetsTimestamp()
    {
        // Arrange
        var notification = new Notification { NotificationId = 7 };
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(notification);
        _repositoryMock.Setup(r => r.UpdateAsync(notification)).ReturnsAsync(true);
        // Act
        var result = await _service.MarkEmailSentAsync(7);
        // Assert
        Assert.True(result);
        Assert.NotNull(notification.EmailSentAt);
        _repositoryMock.Verify(r => r.UpdateAsync(notification), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingNotification_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(7)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(7);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(7), Times.Once);
    }
}
