using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class PlacementRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingPlacement_ReturnsSavedPlacement()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName)) { seed.Placements.Add(new Placement { PlacementId = 1, Name = "Front" }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal("Front", result!.Name);
    }

    [Fact]
    public async Task GetByIdAsync_MissingPlacement_ReturnsNull()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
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
        var repository = new PlacementRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetSpecialAsync_MixedPlacements_ReturnsOnlySpecialPlacements()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName))
        {
            seed.Placements.AddRange(new Placement { PlacementId = 1, Name = "Regular", IsSpecial = false }, new Placement { PlacementId = 2, Name = "Special", IsSpecial = true });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
        // Act
        var result = await repository.GetSpecialAsync();
        // Assert
        var placement = Assert.Single(result);
        Assert.Equal("Special", placement.Name);
    }

    [Fact]
    public async Task AddAsync_NewPlacement_PersistsPlacement()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
        // Act
        var added = await repository.AddAsync(new Placement { PlacementId = 3, Name = "Back" });
        // Assert
        Assert.Equal(3, added.PlacementId);
        await using var read = CreateContext(databaseName);
        Assert.Equal("Back", (await read.Placements.FindAsync(3))!.Name);
    }

    [Fact]
    public async Task UpdateAsync_ExistingPlacement_PersistsChanges()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName)) { seed.Placements.Add(new Placement { PlacementId = 4, Name = "Old" }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
        // Act
        var result = await repository.UpdateAsync(new Placement { PlacementId = 4, Name = "New", IsSpecial = true });
        // Assert
        Assert.True(result);
        await using var read = CreateContext(databaseName);
        var saved = await read.Placements.FindAsync(4);
        Assert.Equal("New", saved!.Name);
        Assert.True(saved.IsSpecial);
    }

    [Fact]
    public async Task DeleteAsync_ExistingPlacement_RemovesPlacement()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using (var seed = CreateContext(databaseName)) { seed.Placements.Add(new Placement { PlacementId = 5, Name = "Delete" }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
        // Act
        var result = await repository.DeleteAsync(5);
        // Assert
        Assert.True(result);
        await using var read = CreateContext(databaseName);
        Assert.Null(await read.Placements.FindAsync(5));
    }

    [Fact]
    public async Task DeleteAsync_MissingPlacement_ReturnsFalse()
    {
        // Arrange
        var databaseName = NewDatabaseName();
        await using var context = CreateContext(databaseName);
        var repository = new PlacementRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
