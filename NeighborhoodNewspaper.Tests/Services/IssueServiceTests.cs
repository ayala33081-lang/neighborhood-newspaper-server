using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NeighborhoodNewspaper.BLL.Mapping;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Tests.Services;

public class IssueServiceTests
{
    private readonly Mock<IIssueRepository> _repositoryMock = new();
    private readonly IssueService _service;

    public IssueServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new IssueService(_repositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingIssue_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Issue { IssueId = 1, IssueNumber = 4, Status = "פתוח" });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(4, result!.IssueNumber);
    }

    [Fact]
    public async Task GetByIdAsync_MissingIssue_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Issue?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_HasIssues_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Issue> { new() { IssueNumber = 1 } });
        // Act
        var result = await _service.GetAllAsync();
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetCurrentAsync_CurrentIssueExists_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetCurrentAsync()).ReturnsAsync(new Issue { IssueId = 3, IssueNumber = 8 });
        // Act
        var result = await _service.GetCurrentAsync();
        // Assert
        Assert.NotNull(result);
        Assert.Equal(8, result!.IssueNumber);
    }

    [Fact]
    public async Task GetCurrentAsync_NoCurrentIssue_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetCurrentAsync()).ReturnsAsync((Issue?)null);
        // Act
        var result = await _service.GetCurrentAsync();
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_NewIssue_ForcesOpenStatus()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Issue>())).ReturnsAsync((Issue i) => i);
        // Act
        var result = await _service.AddAsync(new IssuePostDto { IssueNumber = 5, PageCount = 24 });
        // Assert
        Assert.Equal("פתוח", result.Status);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<Issue>(i => i.Status == "פתוח")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingIssue_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(6)).ReturnsAsync((Issue?)null);
        // Act
        var result = await _service.UpdateAsync(6, new IssueUpdateDto { IssueNumber = 2 });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Issue>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistingIssue_UpdatesDetailsWithoutChangingStatus()
    {
        // Arrange
        var issue = new Issue { IssueId = 6, Status = "בעריכה", IssueNumber = 1 };
        _repositoryMock.Setup(r => r.GetByIdAsync(6)).ReturnsAsync(issue);
        _repositoryMock.Setup(r => r.UpdateAsync(issue)).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateAsync(6, new IssueUpdateDto { IssueNumber = 9, PageCount = 12 });
        // Assert
        Assert.True(result);
        Assert.Equal(9, issue.IssueNumber);
        Assert.Equal("בעריכה", issue.Status);
        _repositoryMock.Verify(r => r.UpdateAsync(issue), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingIssue_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(6)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(6);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(6), Times.Once);
    }

    [Fact]
    public async Task ChangeStatusAsync_MissingIssue_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(6)).ReturnsAsync((Issue?)null);
        // Act
        var result = await _service.ChangeStatusAsync(6, "בעריכה");
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Issue>()), Times.Never);
    }

    [Fact]
    public async Task ChangeStatusAsync_InvalidTransition_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(6)).ReturnsAsync(new Issue { Status = "פתוח" });
        // Act
        var result = await _service.ChangeStatusAsync(6, "נשלח");
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Issue>()), Times.Never);
    }

    [Fact]
    public async Task ChangeStatusAsync_ValidTransition_UpdatesStatus()
    {
        // Arrange
        var issue = new Issue { IssueId = 6, Status = "פתוח" };
        _repositoryMock.Setup(r => r.GetByIdAsync(6)).ReturnsAsync(issue);
        _repositoryMock.Setup(r => r.UpdateAsync(issue)).ReturnsAsync(true);
        // Act
        var result = await _service.ChangeStatusAsync(6, "בעריכה");
        // Assert
        Assert.True(result);
        Assert.Equal("בעריכה", issue.Status);
        _repositoryMock.Verify(r => r.UpdateAsync(issue), Times.Once);
    }

    [Fact]
    public async Task IsPageCountValidAsync_MissingIssue_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(8)).ReturnsAsync((Issue?)null);
        // Act
        var result = await _service.IsPageCountValidAsync(8);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task IsPageCountValidAsync_PageCountMultipleOfTwelve_ReturnsTrue()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(new Issue { PageCount = 24 });
        // Act
        var result = await _service.IsPageCountValidAsync(8);
        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsPageCountValidAsync_InvalidPageCount_ReturnsFalse()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(new Issue { PageCount = 10 });
        // Act
        var result = await _service.IsPageCountValidAsync(8);
        // Assert
        Assert.False(result);
    }
}
