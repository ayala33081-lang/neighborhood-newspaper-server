using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NeighborhoodNewspaper.BLL.Mapping;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Tests.Services;

public class IssuePlacementServiceTests
{
    private readonly Mock<IIssuePlacementRepository> _repositoryMock = new();
    private readonly Mock<IIssueRepository> _issueRepositoryMock = new();
    private readonly IssuePlacementService _service;

    public IssuePlacementServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new IssuePlacementService(_repositoryMock.Object, _issueRepositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingPlacement_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new IssuePlacement { IssuePlacementId = 1, PageNumber = 2 });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result!.PageNumber);
    }

    [Fact]
    public async Task GetByIdAsync_MissingPlacement_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((IssuePlacement?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIssueAsync_HasPlacements_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIssueAsync(3)).ReturnsAsync(new List<IssuePlacement> { new() { IssueId = 3 } });
        // Act
        var result = await _service.GetByIssueAsync(3);
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task AddAsync_MissingIssue_ReturnsNullAndDoesNotAdd()
    {
        // Arrange
        _issueRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync((Issue?)null);
        // Act
        var result = await _service.AddAsync(new IssuePlacementPostDto { IssueId = 3, AdId = 4 });
        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<IssuePlacement>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_LockedIssue_ReturnsNullAndDoesNotAdd()
    {
        // Arrange
        _issueRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Issue { Status = "נעול" });
        // Act
        var result = await _service.AddAsync(new IssuePlacementPostDto { IssueId = 3, AdId = 4 });
        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<IssuePlacement>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_EditableIssue_AddsPlacement()
    {
        // Arrange
        _issueRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Issue { Status = "בעריכה" });
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<IssuePlacement>())).ReturnsAsync((IssuePlacement p) => p);
        // Act
        var result = await _service.AddAsync(new IssuePlacementPostDto { IssueId = 3, AdId = 4 });
        // Assert
        Assert.NotNull(result);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<IssuePlacement>(p => p.IssueId == 3)), Times.Once);
    }

    [Fact]
    public async Task UpdateManuallyAsync_MissingPlacement_ReturnsFalseAndDoesNotCheckIssue()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((IssuePlacement?)null);
        // Act
        var result = await _service.UpdateManuallyAsync(1, new IssuePlacementUpdateDto { PageNumber = 5 });
        // Assert
        Assert.False(result);
        _issueRepositoryMock.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<IssuePlacement>()), Times.Never);
    }

    [Fact]
    public async Task UpdateManuallyAsync_LockedIssue_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new IssuePlacement { IssueId = 3 });
        _issueRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Issue { Status = "נשלח" });
        // Act
        var result = await _service.UpdateManuallyAsync(1, new IssuePlacementUpdateDto { PageNumber = 5 });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<IssuePlacement>()), Times.Never);
    }

    [Fact]
    public async Task UpdateManuallyAsync_EditableIssue_UpdatesPlacementAsManual()
    {
        // Arrange
        var placement = new IssuePlacement { IssuePlacementId = 1, IssueId = 3 };
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(placement);
        _issueRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Issue { Status = "פתוח" });
        _repositoryMock.Setup(r => r.UpdateAsync(placement)).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateManuallyAsync(1, new IssuePlacementUpdateDto { PageNumber = 5, PositionOnPage = "Top" });
        // Assert
        Assert.True(result);
        Assert.True(placement.IsManual);
        Assert.Equal(5, placement.PageNumber);
        _repositoryMock.Verify(r => r.UpdateAsync(placement), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingPlacement_ReturnsFalseAndDoesNotDelete()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((IssuePlacement?)null);
        // Act
        var result = await _service.DeleteAsync(1);
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_EditableIssue_DeletesPlacement()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new IssuePlacement { IssueId = 3 });
        _issueRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Issue { Status = "פתוח" });
        _repositoryMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(1);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }
}
