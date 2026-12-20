using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NeighborhoodNewspaper.BLL.Mapping;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Tests.Services;

public class BillingLineServiceTests
{
    private readonly Mock<IBillingLineRepository> _repositoryMock = new();
    private readonly Mock<IBillingDocumentRepository> _documentRepositoryMock = new();
    private readonly BillingLineService _service;

    public BillingLineServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new BillingLineService(_repositoryMock.Object, _documentRepositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingLine_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new BillingLine { BillingLineId = 1, Description = "Ad", Amount = 5m });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(5m, result!.Amount);
    }

    [Fact]
    public async Task GetByIdAsync_MissingLine_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((BillingLine?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByDocumentAsync_HasLines_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByDocumentAsync(3)).ReturnsAsync(new List<BillingLine> { new() { BillingDocumentId = 3 } });
        // Act
        var result = await _service.GetByDocumentAsync(3);
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task AddAsync_MissingDocument_ReturnsNullAndDoesNotAdd()
    {
        // Arrange
        _documentRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync((BillingDocument?)null);
        // Act
        var result = await _service.AddAsync(new BillingLinePostDto { BillingDocumentId = 3, Description = "Ad" });
        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<BillingLine>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_ExistingDocument_AddsLineAndRecalculatesTotal()
    {
        // Arrange
        _documentRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new BillingDocument { BillingDocumentId = 3 });
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<BillingLine>())).ReturnsAsync((BillingLine l) => l);
        _documentRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new BillingDocument { BillingDocumentId = 3 });
        _repositoryMock.Setup(r => r.GetByDocumentAsync(3)).ReturnsAsync(new List<BillingLine> { new() { Amount = 9m } });
        // Act
        var result = await _service.AddAsync(new BillingLinePostDto { BillingDocumentId = 3, Description = "Ad" });
        // Assert
        Assert.NotNull(result);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<BillingLine>(l => l.Description == "Ad")), Times.Once);
        _documentRepositoryMock.Verify(r => r.UpdateAsync(It.Is<BillingDocument>(d => d.TotalAmount == 9m)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingLine_ReturnsFalseAndDoesNotRecalculate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync((BillingLine?)null);
        // Act
        var result = await _service.UpdateAsync(4, new BillingLineUpdateDto { Amount = 2m });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<BillingLine>()), Times.Never);
        _documentRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<BillingDocument>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ExistingLine_UpdatesLineAndDocumentTotal()
    {
        // Arrange
        var line = new BillingLine { BillingLineId = 4, BillingDocumentId = 3 };
        var document = new BillingDocument { BillingDocumentId = 3 };
        _repositoryMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(line);
        _repositoryMock.Setup(r => r.UpdateAsync(line)).ReturnsAsync(true);
        _documentRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(document);
        _repositoryMock.Setup(r => r.GetByDocumentAsync(3)).ReturnsAsync(new List<BillingLine> { new() { Amount = 7m } });
        _documentRepositoryMock.Setup(r => r.UpdateAsync(document)).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateAsync(4, new BillingLineUpdateDto { Description = "Updated", Amount = 7m });
        // Assert
        Assert.True(result);
        Assert.Equal("Updated", line.Description);
        _documentRepositoryMock.Verify(r => r.UpdateAsync(document), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingLine_ReturnsFalseAndDoesNotDelete()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync((BillingLine?)null);
        // Act
        var result = await _service.DeleteAsync(4);
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingLine_DeletesLineAndRecalculatesTotal()
    {
        // Arrange
        var line = new BillingLine { BillingLineId = 4, BillingDocumentId = 3 };
        var document = new BillingDocument { BillingDocumentId = 3 };
        _repositoryMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(line);
        _repositoryMock.Setup(r => r.DeleteAsync(4)).ReturnsAsync(true);
        _documentRepositoryMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(document);
        _repositoryMock.Setup(r => r.GetByDocumentAsync(3)).ReturnsAsync(new List<BillingLine>());
        _documentRepositoryMock.Setup(r => r.UpdateAsync(document)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(4);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(4), Times.Once);
        _documentRepositoryMock.Verify(r => r.UpdateAsync(document), Times.Once);
    }
}
