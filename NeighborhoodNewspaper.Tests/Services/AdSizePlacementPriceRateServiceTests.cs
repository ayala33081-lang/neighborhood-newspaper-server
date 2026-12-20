using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NeighborhoodNewspaper.BLL.Mapping;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.Tests.Services;

public class AdSizeServiceTests
{
    private readonly Mock<IAdSizeRepository> _repositoryMock = new();
    private readonly AdSizeService _service;

    public AdSizeServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new AdSizeService(_repositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingSize_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new AdSize { SizeId = 1, Name = "Half", PageFraction = .5m });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal("Half", result!.Name);
        _repositoryMock.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_MissingSize_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(9)).ReturnsAsync((AdSize?)null);
        // Act
        var result = await _service.GetByIdAsync(9);
        // Assert
        Assert.Null(result);
        _repositoryMock.Verify(r => r.GetByIdAsync(9), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_HasSizes_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<AdSize> { new() { SizeId = 1, Name = "Full" } });
        // Act
        var result = await _service.GetAllAsync();
        // Assert
        Assert.Single(result);
        Assert.Equal("Full", result[0].Name);
    }

    [Fact]
    public async Task AddAsync_ValidDto_AddsAndReturnsSize()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<AdSize>())).ReturnsAsync((AdSize s) => { s.SizeId = 3; return s; });
        // Act
        var result = await _service.AddAsync(new AdSizePostDto { Name = "Quarter", PageFraction = .25m });
        // Assert
        Assert.Equal(3, result.SizeId);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<AdSize>(s => s.Name == "Quarter" && s.PageFraction == .25m)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingSize_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AdSize>())).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateAsync(4, new AdSizeUpdateDto { Name = "Updated", PageFraction = .75m });
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<AdSize>(s => s.SizeId == 4 && s.Name == "Updated")), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingSize_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(4)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(4);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(4), Times.Once);
    }
}

public class PlacementServiceTests
{
    private readonly Mock<IPlacementRepository> _repositoryMock = new();
    private readonly PlacementService _service;

    public PlacementServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new PlacementService(_repositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingPlacement_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Placement { PlacementId = 1, Name = "Front", IsSpecial = true });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.True(result!.IsSpecial);
    }

    [Fact]
    public async Task GetByIdAsync_MissingPlacement_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((Placement?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_HasPlacements_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Placement> { new() { Name = "A" } });
        // Act
        var result = await _service.GetAllAsync();
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task GetSpecialAsync_HasSpecialPlacements_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetSpecialAsync()).ReturnsAsync(new List<Placement> { new() { Name = "Cover", IsSpecial = true } });
        // Act
        var result = await _service.GetSpecialAsync();
        // Assert
        Assert.Single(result);
        Assert.True(result[0].IsSpecial);
    }

    [Fact]
    public async Task AddAsync_ValidDto_AddsPlacement()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Placement>())).ReturnsAsync((Placement p) => p);
        // Act
        var result = await _service.AddAsync(new PlacementPostDto { Name = "Back", IsSpecial = false });
        // Assert
        Assert.Equal("Back", result.Name);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<Placement>(p => p.Name == "Back")), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingPlacement_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Placement>())).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateAsync(5, new PlacementUpdateDto { Name = "Changed", IsSpecial = true });
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<Placement>(p => p.PlacementId == 5)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingPlacement_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(5);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(5), Times.Once);
    }
}

public class PriceRateServiceTests
{
    private readonly Mock<IPriceRateRepository> _repositoryMock = new();
    private readonly PriceRateService _service;

    public PriceRateServiceTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PartBProfile>(), NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        _service = new PriceRateService(_repositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingRate_ReturnsMappedDto()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new PriceRate { PriceRateId = 1, Price = 12m });
        // Act
        var result = await _service.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal(12m, result!.Price);
    }

    [Fact]
    public async Task GetByIdAsync_MissingRate_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync((PriceRate?)null);
        // Act
        var result = await _service.GetByIdAsync(2);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_HasRates_ReturnsMappedList()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<PriceRate> { new() { Price = 8m } });
        // Act
        var result = await _service.GetAllAsync();
        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task AddAsync_FutureRate_AddsRate()
    {
        // Arrange
        var effective = DateTime.UtcNow.AddDays(2);
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<PriceRate>())).ReturnsAsync((PriceRate r) => r);
        // Act
        var result = await _service.AddAsync(new PriceRatePostDto { CustomerType = "Local", Price = 20m, EffectiveFrom = effective });
        // Assert
        Assert.Equal(20m, result.Price);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<PriceRate>(p => p.Price == 20m)), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingRate_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync((PriceRate?)null);
        // Act
        var result = await _service.UpdateAsync(7, new PriceRateUpdateDto { EffectiveFrom = DateTime.UtcNow.AddDays(1) });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PriceRate>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_AlreadyEffectiveRate_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new PriceRate { EffectiveFrom = DateTime.UtcNow.AddMinutes(-1) });
        // Act
        var result = await _service.UpdateAsync(7, new PriceRateUpdateDto { EffectiveFrom = DateTime.UtcNow.AddDays(1) });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PriceRate>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_PastEffectiveDateDto_ReturnsFalseAndDoesNotUpdate()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new PriceRate { EffectiveFrom = DateTime.UtcNow.AddDays(1) });
        // Act
        var result = await _service.UpdateAsync(7, new PriceRateUpdateDto { EffectiveFrom = DateTime.UtcNow.AddMinutes(-1) });
        // Assert
        Assert.False(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PriceRate>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_FutureRate_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new PriceRate { EffectiveFrom = DateTime.UtcNow.AddDays(1) });
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<PriceRate>())).ReturnsAsync(true);
        // Act
        var result = await _service.UpdateAsync(7, new PriceRateUpdateDto { Price = 30m, EffectiveFrom = DateTime.UtcNow.AddDays(2) });
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.UpdateAsync(It.Is<PriceRate>(p => p.Price == 30m)), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingRate_ReturnsRepositoryResult()
    {
        // Arrange
        _repositoryMock.Setup(r => r.DeleteAsync(3)).ReturnsAsync(true);
        // Act
        var result = await _service.DeleteAsync(3);
        // Assert
        Assert.True(result);
        _repositoryMock.Verify(r => r.DeleteAsync(3), Times.Once);
    }

    [Fact]
    public async Task CalculatePriceAsync_RatesBeforeIssueDate_ReturnsLatestApplicablePrice()
    {
        // Arrange
        var issueDate = DateTime.UtcNow;
        _repositoryMock.Setup(r => r.GetRatesAsync(1, 2, "Local")).ReturnsAsync(new List<PriceRate>
        {
            new() { Price = 10m, EffectiveFrom = issueDate.AddDays(-3) },
            new() { Price = 15m, EffectiveFrom = issueDate.AddDays(-1) },
            new() { Price = 99m, EffectiveFrom = issueDate.AddDays(1) }
        });
        // Act
        var result = await _service.CalculatePriceAsync(1, 2, "Local", issueDate);
        // Assert
        Assert.Equal(15m, result);
    }

    [Fact]
    public async Task CalculatePriceAsync_NoApplicableRate_ReturnsNull()
    {
        // Arrange
        _repositoryMock.Setup(r => r.GetRatesAsync(1, 2, "Local")).ReturnsAsync(new List<PriceRate>());
        // Act
        var result = await _service.CalculatePriceAsync(1, 2, "Local", DateTime.UtcNow);
        // Assert
        Assert.Null(result);
    }
}
