using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using static NeighborhoodNewspaper.Tests.Controllers.ControllerTestHelpers;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class IssuesControllerTests
{
    private readonly Mock<IIssueService> _serviceMock = new();
    private IssuesController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetAll_ServiceReturnsIssues_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<IssueDto> { new() { IssueId = 1 } }; _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(values);
        // Act
        var result = await Controller.GetAll();
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCurrent_CurrentIssueExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new IssueDto { IssueId = 1 }; _serviceMock.Setup(s => s.GetCurrentAsync()).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetCurrent();
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetCurrentAsync(), Times.Once);
    }

    [Fact]
    public async Task GetCurrent_NoCurrentIssue_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetCurrentAsync()).ReturnsAsync((IssueDto?)null);
        // Act
        var result = await Controller.GetCurrent();
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetCurrentAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_IssueExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new IssueDto { IssueId = 2 }; _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_IssueMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync((IssueDto?)null);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task IsPageCountValid_ExistingIssue_ReturnsOkObjectResultWithValue()
    {
        // Arrange
        _serviceMock.Setup(s => s.IsPageCountValidAsync(3)).ReturnsAsync(true);
        // Act
        var result = await Controller.IsPageCountValid(3);
        // Assert
        Assert.Equal(true, AssertOk(result).Value); _serviceMock.Verify(s => s.IsPageCountValidAsync(3), Times.Once);
    }

    [Fact]
    public async Task IsPageCountValid_MissingIssue_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.IsPageCountValidAsync(3)).ReturnsAsync((bool?)null);
        // Act
        var result = await Controller.IsPageCountValid(3);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.IsPageCountValidAsync(3), Times.Once);
    }

    [Fact]
    public async Task Post_ValidDto_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new IssuePostDto(); var created = new IssueDto { IssueId = 4 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(IssuesController.GetById), 4).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new IssueUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(5, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(5, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateAsync(5, dto), Times.Once);
    }

    [Fact]
    public async Task Put_IssueMissing_ReturnsNotFoundResult()
    {
        // Arrange
        var dto = new IssueUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(5, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(5, dto);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.UpdateAsync(5, dto), Times.Once);
    }

    [Fact]
    public async Task ChangeStatus_TransitionSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.ChangeStatusAsync(6, "בעריכה")).ReturnsAsync(true);
        // Act
        var result = await Controller.ChangeStatus(6, "בעריכה");
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.ChangeStatusAsync(6, "בעריכה"), Times.Once);
    }

    [Fact]
    public async Task ChangeStatus_TransitionFails_ReturnsBadRequestObjectResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.ChangeStatusAsync(6, "נשלח")).ReturnsAsync(false);
        // Act
        var result = await Controller.ChangeStatus(6, "נשלח");
        // Assert
        Assert.IsType<BadRequestObjectResult>(result); _serviceMock.Verify(s => s.ChangeStatusAsync(6, "נשלח"), Times.Once);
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
    public async Task Delete_IssueMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(7)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(7);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(7), Times.Once);
    }
}

public class IssuePlacementsControllerTests
{
    private readonly Mock<IIssuePlacementService> _serviceMock = new();
    private IssuePlacementsController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetByIssue_ServiceReturnsPlacements_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<IssuePlacementDto> { new() { IssuePlacementId = 1 } }; _serviceMock.Setup(s => s.GetByIssueAsync(2)).ReturnsAsync(values);
        // Act
        var result = await Controller.GetByIssue(2);
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIssueAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_PlacementExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new IssuePlacementDto { IssuePlacementId = 3 }; _serviceMock.Setup(s => s.GetByIdAsync(3)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(3);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(3), Times.Once);
    }

    [Fact]
    public async Task GetById_PlacementMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(3)).ReturnsAsync((IssuePlacementDto?)null);
        // Act
        var result = await Controller.GetById(3);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(3), Times.Once);
    }

    [Fact]
    public async Task Post_AddSucceeds_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new IssuePlacementPostDto(); var created = new IssuePlacementDto { IssuePlacementId = 4 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(IssuePlacementsController.GetById), 4).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Post_AddFails_ReturnsBadRequestObjectResult()
    {
        // Arrange
        var dto = new IssuePlacementPostDto(); _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync((IssuePlacementDto?)null);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new IssuePlacementUpdateDto(); _serviceMock.Setup(s => s.UpdateManuallyAsync(5, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(5, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateManuallyAsync(5, dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateFails_ReturnsBadRequestObjectResult()
    {
        // Arrange
        var dto = new IssuePlacementUpdateDto(); _serviceMock.Setup(s => s.UpdateManuallyAsync(5, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(5, dto);
        // Assert
        Assert.IsType<BadRequestObjectResult>(result); _serviceMock.Verify(s => s.UpdateManuallyAsync(5, dto), Times.Once);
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
    public async Task Delete_PlacementMissing_ReturnsBadRequestObjectResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(6)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(6);
        // Assert
        Assert.IsType<BadRequestObjectResult>(result); _serviceMock.Verify(s => s.DeleteAsync(6), Times.Once);
    }
}
