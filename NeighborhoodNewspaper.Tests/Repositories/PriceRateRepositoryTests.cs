using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class PriceRateRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingRate_ReturnsSavedRate()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db)) { seed.PriceRates.Add(new PriceRate { PriceRateId = 1, SizeId = 1, PlacementId = 1, CustomerType = "Local", Price = 10m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal(10m, result!.Price);
    }

    [Fact]
    public async Task GetByIdAsync_MissingRate_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetRatesAsync_MixedRates_ReturnsMatchingRatesInIdOrder()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db))
        {
            seed.PriceRates.AddRange(
                new PriceRate { PriceRateId = 3, SizeId = 1, PlacementId = 2, CustomerType = "Local", Price = 30m },
                new PriceRate { PriceRateId = 1, SizeId = 1, PlacementId = 2, CustomerType = "Local", Price = 10m },
                new PriceRate { PriceRateId = 2, SizeId = 1, PlacementId = 2, CustomerType = "Business", Price = 20m },
                new PriceRate { PriceRateId = 4, SizeId = 9, PlacementId = 2, CustomerType = "Local", Price = 40m });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(db); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.GetRatesAsync(1, 2, "Local");
        // Assert
        Assert.Equal(new[] { 1, 3 }, result.Select(r => r.PriceRateId));
        Assert.Equal(new[] { 10m, 30m }, result.Select(r => r.Price));
    }

    [Fact]
    public async Task GetRatesAsync_NoMatchingRates_ReturnsEmptyList()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db)) { seed.PriceRates.Add(new PriceRate { PriceRateId = 1, SizeId = 1, PlacementId = 1, CustomerType = "Local" }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.GetRatesAsync(2, 1, "Local");
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewRate_PersistsRate()
    {
        // Arrange
        var db = NewDatabaseName(); await using var context = CreateContext(db); var repository = new PriceRateRepository(context);
        // Act
        await repository.AddAsync(new PriceRate { PriceRateId = 5, CustomerType = "Local", Price = 25m });
        // Assert
        await using var read = CreateContext(db); Assert.Equal(25m, (await read.PriceRates.FindAsync(5))!.Price);
    }

    [Fact]
    public async Task UpdateAsync_ExistingRate_PersistsChanges()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db)) { seed.PriceRates.Add(new PriceRate { PriceRateId = 6, Price = 5m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.UpdateAsync(new PriceRate { PriceRateId = 6, Price = 15m });
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Equal(15m, (await read.PriceRates.FindAsync(6))!.Price);
    }

    [Fact]
    public async Task DeleteAsync_ExistingRate_RemovesRate()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db)) { seed.PriceRates.Add(new PriceRate { PriceRateId = 7 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.DeleteAsync(7);
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Null(await read.PriceRates.FindAsync(7));
    }

    [Fact]
    public async Task DeleteAsync_MissingRate_ReturnsFalse()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new PriceRateRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
