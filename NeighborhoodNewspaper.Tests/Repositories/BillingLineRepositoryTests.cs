using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class BillingLineRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingLine_ReturnsSavedLine()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingLines.Add(new BillingLine { BillingLineId = 1, BillingDocumentId = 2, Description = "Ad", Amount = 10m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal(10m, result!.Amount);
    }

    [Fact]
    public async Task GetByIdAsync_MissingLine_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByDocumentAsync_MixedLines_ReturnsOnlyMatchingLines()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingLines.AddRange(new BillingLine { BillingLineId = 1, BillingDocumentId = 7, Amount = 1m }, new BillingLine { BillingLineId = 2, BillingDocumentId = 8, Amount = 2m }, new BillingLine { BillingLineId = 3, BillingDocumentId = 7, Amount = 3m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.GetByDocumentAsync(7);
        // Assert
        Assert.Equal(new[] { 1, 3 }, result.Select(l => l.BillingLineId)); Assert.All(result, l => Assert.Equal(7, l.BillingDocumentId));
    }

    [Fact]
    public async Task GetByDocumentAsync_NoMatchingLines_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.GetByDocumentAsync(9);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewLine_PersistsLine()
    {
        // Arrange
        var db = NewDatabaseName(); await using var context = CreateContext(db); var repository = new BillingLineRepository(context);
        // Act
        await repository.AddAsync(new BillingLine { BillingLineId = 4, Amount = 7m, Description = "New" });
        // Assert
        await using var read = CreateContext(db); Assert.Equal("New", (await read.BillingLines.FindAsync(4))!.Description);
    }

    [Fact]
    public async Task UpdateAsync_ExistingLine_PersistsChanges()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingLines.Add(new BillingLine { BillingLineId = 5, Amount = 1m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.UpdateAsync(new BillingLine { BillingLineId = 5, Amount = 8m });
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Equal(8m, (await read.BillingLines.FindAsync(5))!.Amount);
    }

    [Fact]
    public async Task DeleteAsync_ExistingLine_RemovesLine()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingLines.Add(new BillingLine { BillingLineId = 6 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.DeleteAsync(6);
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Null(await read.BillingLines.FindAsync(6));
    }

    [Fact]
    public async Task DeleteAsync_MissingLine_ReturnsFalse()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingLineRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
