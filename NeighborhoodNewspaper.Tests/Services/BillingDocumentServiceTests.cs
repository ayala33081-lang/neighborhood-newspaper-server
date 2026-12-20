using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NeighborhoodNewspaper.BLL.Mapping;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Tests.Services;

public class BillingDocumentServiceTests
{
    private readonly Mock<IBillingDocumentRepository> _repositoryMock = new();
    private readonly Mock<IBillingLineRepository> _lineRepositoryMock = new();
    private readonly BillingDocumentService _service;

    public BillingDocumentServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new BillingDocumentService(_repositoryMock.Object, _lineRepositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingDocument_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new BillingDocument { BillingDocumentId = 1, TotalAmount = 10m });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(10m, result!.TotalAmount);
    }

    [Fact]
    public async Task GetByIdAsync_MissingDocument_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((BillingDocument?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_HasDocuments_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<BillingDocument> { new() { BillingDocumentId = 1 } });
        // Act
        var result = await _service.GetAllAsync();
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetByCustomerAsync_HasDocuments_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByCustomerAsync(3)).ReturnsAsync(new List<BillingDocument> { new() { CustomerId = 3 } });
        // Act
        var result = await _service.GetByCustomerAsync(3);
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetByIssueAsync_NoDocuments_ReturnsEmptyList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIssueAsync(3)).ReturnsAsync(new List<BillingDocument>());
        // Act
        var result = await _service.GetByIssueAsync(3);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewDocument_StartsWithZeroTotal()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<BillingDocument>())).ReturnsAsync((BillingDocument d) => d);
        // Act
        var result = await _service.AddAsync(new BillingDocumentPostDto { CustomerId = 3, IssueId = 4 });
        // Assert
        Assert.Equal(0m, result.TotalAmount);
        Assert.NotEqual(default, result.CreatedAt);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<BillingDocument>(d => d.TotalAmount == 0m)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingDocument_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((BillingDocument?)null);
        // Act
        var result = await _service.UpdateAsync(5, new BillingDocumentUpdateDto { TotalAmount = 12m });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<BillingDocument>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistingDocument_UpdatesTotalAndFile()
    {
        // Arrange
        var document = new BillingDocument { BillingDocumentId = 5 };
        _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(document);
        _repositoryMock.Setup(r => r.UpdateAsync(document)).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateAsync(5, new BillingDocumentUpdateDto { TotalAmount = 12m, FileId = 8 });
        // Assert
        Assert.True(result);
        Assert.Equal(12m, document.TotalAmount);
        Assert.Equal(8, document.FileId);
    }

    [Fact]
    public async Task DeleteAsync_ExistingDocument_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(5);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task RecalculateTotalAsync_MissingDocument_ReturnsNullAndDoesNotReadLines()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((BillingDocument?)null);
        // Act
        var result = await _service.RecalculateTotalAsync(5);
        // Assert
        Assert.Null(result);
        _lineRepositoryMock.Verify(r => r.GetByDocumentAsync(5), Times.Never);
    }

    [Fact]
    public async Task RecalculateTotalAsync_ExistingDocument_SumsLinesAndUpdatesDocument()
    {
        // Arrange
        var document = new BillingDocument { BillingDocumentId = 5, TotalAmount = 1m };
        _repositoryMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(document);
        _lineRepositoryMock.Setup(r => r.GetByDocumentAsync(5)).ReturnsAsync(new List<BillingLine> { new() { Amount = 4m }, new() { Amount = 6.5m } });
        _repositoryMock.Setup(r => r.UpdateAsync(document)).ReturnsAsync(true);
        // Act
        var result = await _service.RecalculateTotalAsync(5);
        // Assert
        Assert.Equal(10.5m, result);
        Assert.Equal(10.5m, document.TotalAmount);
        _repositoryMock.Verify(r => r.UpdateAsync(document), Times.Once);
    }
}
