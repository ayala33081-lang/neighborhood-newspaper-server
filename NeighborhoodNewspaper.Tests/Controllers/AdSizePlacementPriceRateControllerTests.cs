using Microsoft.AspNetCore.Mvc;
using Moq;
using NeighborhoodNewspaper.Api.Controllers;
using NeighborhoodNewspaper.BLL.Services;
using NeighborhoodNewspaper.DTO;
using static NeighborhoodNewspaper.Tests.Controllers.ControllerTestHelpers;

namespace NeighborhoodNewspaper.Tests.Controllers;

public class AdSizesControllerTests
{
    private readonly Mock<IAdSizeService> _serviceMock = new();
    private AdSizesController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetAll_ServiceReturnsSizes_ReturnsOkObjectResult()
    {
        // Arrange
        var sizes = new List<AdSizeDto> { new() { SizeId = 1 } };
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(sizes);
        // Act
        var result = await Controller.GetAll();
        // Assert
        Assert.Same(sizes, AssertOk(result).Value);
        _serviceMock.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_SizeExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new AdSizeDto { SizeId = 2 };
        _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.Same(dto, AssertOk(result).Value);
        _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_SizeMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync((AdSizeDto?)null);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
        _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task Post_ValidDto_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new AdSizePostDto { Name = "Half" };
        var created = new AdSizeDto { SizeId = 3 };
        _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(AdSizesController.GetById), 3).Value);
        _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new AdSizeUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(4, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(4, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateAsync(4, dto), Times.Once);
    }

    [Fact]
    public async Task Put_SizeMissing_ReturnsNotFoundResult()
    {
        // Arrange
        var dto = new AdSizeUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(4, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(4, dto);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.UpdateAsync(4, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_DeleteSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(5)).ReturnsAsync(true);
        // Act
        var result = await Controller.Delete(5);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task Delete_SizeMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(5)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(5);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(5), Times.Once);
    }
}

public class PlacementsControllerTests
{
    private readonly Mock<IPlacementService> _serviceMock = new();
    private PlacementsController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetAll_ServiceReturnsPlacements_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<PlacementDto> { new() { PlacementId = 1 } }; _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(values);
        // Act
        var result = await Controller.GetAll();
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetSpecial_ServiceReturnsPlacements_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<PlacementDto> { new() { PlacementId = 1, IsSpecial = true } }; _serviceMock.Setup(s => s.GetSpecialAsync()).ReturnsAsync(values);
        // Act
        var result = await Controller.GetSpecial();
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetSpecialAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_PlacementExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new PlacementDto { PlacementId = 2 }; _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_PlacementMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync((PlacementDto?)null);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task Post_ValidDto_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new PlacementPostDto(); var created = new PlacementDto { PlacementId = 3 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(PlacementsController.GetById), 3).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new PlacementUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(4, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(4, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateAsync(4, dto), Times.Once);
    }

    [Fact]
    public async Task Put_PlacementMissing_ReturnsNotFoundResult()
    {
        // Arrange
        var dto = new PlacementUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(4, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(4, dto);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.UpdateAsync(4, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_DeleteSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(5)).ReturnsAsync(true);
        // Act
        var result = await Controller.Delete(5);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task Delete_PlacementMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(5)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(5);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(5), Times.Once);
    }
}

public class PriceRatesControllerTests
{
    private readonly Mock<IPriceRateService> _serviceMock = new();
    private PriceRatesController Controller => new(_serviceMock.Object);

    [Fact]
    public async Task GetAll_ServiceReturnsRates_ReturnsOkObjectResult()
    {
        // Arrange
        var values = new List<PriceRateDto> { new() { PriceRateId = 1 } }; _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(values);
        // Act
        var result = await Controller.GetAll();
        // Assert
        Assert.Same(values, AssertOk(result).Value); _serviceMock.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_RateMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync((PriceRateDto?)null);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.IsType<NotFoundResult>(result.Result); _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task GetById_RateExists_ReturnsOkObjectResult()
    {
        // Arrange
        var dto = new PriceRateDto { PriceRateId = 2 }; _serviceMock.Setup(s => s.GetByIdAsync(2)).ReturnsAsync(dto);
        // Act
        var result = await Controller.GetById(2);
        // Assert
        Assert.Same(dto, AssertOk(result).Value); _serviceMock.Verify(s => s.GetByIdAsync(2), Times.Once);
    }

    [Fact]
    public async Task Calculate_MatchingPrice_ReturnsOkObjectResultWithPrice()
    {
        // Arrange
        var date = DateTime.UtcNow; _serviceMock.Setup(s => s.CalculatePriceAsync(1, 2, "Local", date)).ReturnsAsync(25m);
        // Act
        var result = await Controller.Calculate(1, 2, "Local", date);
        // Assert
        Assert.Equal(25m, AssertOk(result).Value); _serviceMock.Verify(s => s.CalculatePriceAsync(1, 2, "Local", date), Times.Once);
    }

    [Fact]
    public async Task Calculate_NoMatchingPrice_ReturnsNotFoundObjectResult()
    {
        // Arrange
        var date = DateTime.UtcNow; _serviceMock.Setup(s => s.CalculatePriceAsync(1, 2, "Local", date)).ReturnsAsync((decimal?)null);
        // Act
        var result = await Controller.Calculate(1, 2, "Local", date);
        // Assert
        var notFound = Assert.IsType<NotFoundObjectResult>(result.Result); Assert.NotNull(notFound.Value); _serviceMock.Verify(s => s.CalculatePriceAsync(1, 2, "Local", date), Times.Once);
    }

    [Fact]
    public async Task Post_ValidDto_ReturnsCreatedAtActionResultWithValue()
    {
        // Arrange
        var dto = new PriceRatePostDto(); var created = new PriceRateDto { PriceRateId = 3 }; _serviceMock.Setup(s => s.AddAsync(dto)).ReturnsAsync(created);
        // Act
        var result = await Controller.Post(dto);
        // Assert
        Assert.Same(created, AssertCreated(result, nameof(PriceRatesController.GetById), 3).Value); _serviceMock.Verify(s => s.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Put_UpdateSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        var dto = new PriceRateUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(4, dto)).ReturnsAsync(true);
        // Act
        var result = await Controller.Put(4, dto);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.UpdateAsync(4, dto), Times.Once);
    }

    [Fact]
    public async Task Put_RateMissing_ReturnsNotFoundResult()
    {
        // Arrange
        var dto = new PriceRateUpdateDto(); _serviceMock.Setup(s => s.UpdateAsync(4, dto)).ReturnsAsync(false);
        // Act
        var result = await Controller.Put(4, dto);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.UpdateAsync(4, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_DeleteSucceeds_ReturnsNoContentResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(5)).ReturnsAsync(true);
        // Act
        var result = await Controller.Delete(5);
        // Assert
        Assert.IsType<NoContentResult>(result); _serviceMock.Verify(s => s.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task Delete_RateMissing_ReturnsNotFoundResult()
    {
        // Arrange
        _serviceMock.Setup(s => s.DeleteAsync(5)).ReturnsAsync(false);
        // Act
        var result = await Controller.Delete(5);
        // Assert
        Assert.IsType<NotFoundResult>(result); _serviceMock.Verify(s => s.DeleteAsync(5), Times.Once);
    }
}
