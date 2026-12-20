using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using static NeighborhoodNewspaper.Tests.Controllers.ControllerTestHelpers;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class NotificationsControllerTests
{
    private readonly Mock<INotificationService> _serviceMock = new();
    private NotificationsController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetByUser_ServiceReturnsNotifications_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<NotificationDto> { new() { NotificationId = 1 } }; _serviceMock.Setup(s => s.GetByUserAsync(2)).ReturnsAsync(values);
        // Act
        var result = await Controller.GetByUser(2);
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByUserAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetUnread_ServiceReturnsNotifications_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<NotificationDto> { new() { NotificationId = 1 } }; _serviceMock.Setup(s => s.GetUnreadByUserAsync(2)).ReturnsAsync(values);
        // Act
        var result = await Controller.GetUnread(2);
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetUnreadByUserAsync(2), Times.Once);
    }

    [Fact]
    public async Task CountUnread_ServiceReturnsCount_ReturnsOkObjectResultWithValue()
    {
        // Arrange
        _serviceMock.Setup(s => s.CountUnreadAsync(2)).ReturnsAsync(4);
        // Act
        var result = await Controller.CountUnread(2);
        // Assert
        Assert.Equal(4, AssertOk(result).Value); _serviceMock.Verify(s => s.CountUnreadAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_NotificationExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new NotificationDto { NotificationId = 3 }; _serviceMock.Setup(s => s.GetByIdAsync(3)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(3);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(3), Times.Once);
    }

    [Fact]
    public async Task GetById_NotificationMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(3)).ReturnsAsync((NotificationDto?)null);
        // Act
        var result = await Controller.GetById(3);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(3), Times.Once);
    }

    [Fact]
    public async Task Post_ValidDto_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new NotificationPostDto(); var created = new NotificationDto { NotificationId = 4 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(NotificationsController.GetById), 4).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task MarkAsRead_Succeeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.MarkAsReadAsync(5)).ReturnsAsync(true);
        // Act
        var result = await Controller.MarkAsRead(5);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.MarkAsReadAsync(5), Times.Once);
    }

    [Fact]
    public async Task MarkAsRead_NotificationMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.MarkAsReadAsync(5)).ReturnsAsync(false);
        // Act
        var result = await Controller.MarkAsRead(5);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.MarkAsReadAsync(5), Times.Once);
    }

    [Fact]
    public async Task MarkEmailSent_Succeeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.MarkEmailSentAsync(6)).ReturnsAsync(true);
        // Act
        var result = await Controller.MarkEmailSent(6);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.MarkEmailSentAsync(6), Times.Once);
    }

    [Fact]
    public async Task MarkEmailSent_NotificationMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.MarkEmailSentAsync(6)).ReturnsAsync(false);
        // Act
        var result = await Controller.MarkEmailSent(6);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.MarkEmailSentAsync(6), Times.Once);
    }

    [Fact]
    public async Task Delete_DeleteSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(7)).ReturnsAsync(true);
        // Act
        var result = await Controller.Delete(7);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.DeleteAsync(7), Times.Once);
    }

    [Fact]
    public async Task Delete_NotificationMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(7)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(7);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(7), Times.Once);
    }
}

public class BillingDocumentsControllerTests
{
    private readonly Mock<IBillingDocumentService> _serviceMock = new();
    private BillingDocumentsController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetAll_ServiceReturnsDocuments_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<BillingDocumentDto> { new() { BillingDocumentId = 1 } }; _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(values);
        // Act
        var result = await Controller.GetAll();
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByCustomer_ServiceReturnsDocuments_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<BillingDocumentDto> { new() { BillingDocumentId = 1 } }; _serviceMock.Setup(s => s.GetByCustomerAsync(2)).ReturnsAsync(values);
        // Act
        var result = await Controller.GetByCustomer(2);
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByCustomerAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetByIssue_ServiceReturnsDocuments_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<BillingDocumentDto> { new() { BillingDocumentId = 1 } }; _serviceMock.Setup(s => s.GetByIssueAsync(3)).ReturnsAsync(values);
        // Act
        var result = await Controller.GetByIssue(3);
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIssueAsync(3), Times.Once);
    }

    [Fact]
    public async Task GetById_DocumentExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new BillingDocumentDto { BillingDocumentId = 4 }; _serviceMock.Setup(s => s.GetByIdAsync(4)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(4);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(4), Times.Once);
    }

    [Fact]
    public async Task GetById_DocumentMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(4)).ReturnsAsync((BillingDocumentDto?)null);
        // Act
        var result = await Controller.GetById(4);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(4), Times.Once);
    }

    [Fact]
    public async Task Post_ValidDto_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new BillingDocumentPostDto(); var created = new BillingDocumentDto { BillingDocumentId = 5 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(BillingDocumentsController.GetById), 5).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new BillingDocumentUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(6, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(6, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateAsync(6, dto), Times.Once);
    }

    [Fact]
    public async Task Put_DocumentMissing_ReturnsNotFoundResult()
    {
        // Arrange
        var dto = new BillingDocumentUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(6, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(6, dto);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.UpdateAsync(6, dto), Times.Once);
    }

    [Fact]
    public async Task Recalculate_ExistingDocument_ReturnsOkObjectResultWithTotal()
    {
        // Arrange
        _serviceMock.Setup(s => s.RecalculateTotalAsync(7)).ReturnsAsync(19.5m);
        // Act
        var result = await Controller.Recalculate(7);
        // Assert
        Assert.Equal(19.5m, AssertOk(result).Value); _serviceMock.Verify(s => s.RecalculateTotalAsync(7), Times.Once);
    }

    [Fact]
    public async Task Recalculate_DocumentMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.RecalculateTotalAsync(7)).ReturnsAsync((decimal?)null);
        // Act
        var result = await Controller.Recalculate(7);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.RecalculateTotalAsync(7), Times.Once);
    }

    [Fact]
    public async Task Delete_DeleteSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(8)).ReturnsAsync(true);
        // Act
        var result = await Controller.Delete(8);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.DeleteAsync(8), Times.Once);
    }

    [Fact]
    public async Task Delete_DocumentMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(8)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(8);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(8), Times.Once);
    }
}

public class BillingLinesControllerTests
{
    private readonly Mock<IBillingLineService> _serviceMock = new();
    private BillingLinesController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetByDocument_ServiceReturnsLines_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<BillingLineDto> { new() { BillingLineId = 1 } }; _serviceMock.Setup(s => s.GetByDocumentAsync(2)).ReturnsAsync(values);
        // Act
        var result = await Controller.GetByDocument(2);
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByDocumentAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_LineExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new BillingLineDto { BillingLineId = 3 }; _serviceMock.Setup(s => s.GetByIdAsync(3)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(3);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(3), Times.Once);
    }

    [Fact]
    public async Task GetById_LineMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(3)).ReturnsAsync((BillingLineDto?)null);
        // Act
        var result = await Controller.GetById(3);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(3), Times.Once);
    }

    [Fact]
    public async Task Post_AddSucceeds_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new BillingLinePostDto(); var created = new BillingLineDto { BillingLineId = 4 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(BillingLinesController.GetById), 4).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Post_MissingDocument_ReturnsBadRequestObjectResult()
    {
        // Arrange
        var dto = new BillingLinePostDto(); _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync((BillingLineDto?)null);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new BillingLineUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(5, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(5, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateAsync(5, dto), Times.Once);
    }

    [Fact]
    public async Task Put_LineMissing_ReturnsNotFoundResult()
    {
        // Arrange
        var dto = new BillingLineUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(5, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(5, dto);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.UpdateAsync(5, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_DeleteSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(6)).ReturnsAsync(true);
        // Act
        var result = await Controller.Delete(6);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.DeleteAsync(6), Times.Once);
    }

    [Fact]
    public async Task Delete_LineMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(6)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(6);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(6), Times.Once);
    }
}
