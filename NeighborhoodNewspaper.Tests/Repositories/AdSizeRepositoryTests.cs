using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class AdSizeRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingSize_ReturnsSavedSize()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName))
        {
            seed.AdSizes.Add(new AdSize { SizeId = 1, Name = "Half", PageFraction = .5m });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.NotNull(result);
        Assert.Equal("Half", result!.Name);
    }

    [Fact]
    public async Task GetByIdAsync_MissingSize_ReturnsNull()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewSize_PersistsSize()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var added = await repository.AddAsync(new AdSize { SizeId = 2, Name = "Quarter", PageFraction = .25m });
        // Assert
        Assert.Equal(2, added.SizeId);
        await using var read = CreateContext(databaseName);
        Assert.Equal("Quarter", (await read.AdSizes.FindAsync(2))!.Name);
    }

    [Fact]
    public async Task UpdateAsync_ExistingSize_PersistsChanges()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName))
        {
            seed.AdSizes.Add(new AdSize { SizeId = 3, Name = "Old" });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var result = await repository.UpdateAsync(new AdSize { SizeId = 3, Name = "New", PageFraction = .75m });
        // Assert
        Assert.True(result);
        await using var read = CreateContext(databaseName);
        var saved = await read.AdSizes.FindAsync(3);
        Assert.Equal("New", saved!.Name);
        Assert.Equal(.75m, saved.PageFraction);
    }

    [Fact]
    public async Task DeleteAsync_ExistingSize_RemovesSize()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName))
        {
            seed.AdSizes.Add(new AdSize { SizeId = 4, Name = "Delete" });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var result = await repository.DeleteAsync(4);
        // Assert
        Assert.True(result);
        await using var read = CreateContext(databaseName);
        Assert.Null(await read.AdSizes.FindAsync(4));
    }

    [Fact]
    public async Task DeleteAsync_MissingSize_ReturnsFalse()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new AdSizeRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
