using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class IssuePlacementRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingPlacement_ReturnsSavedPlacement()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.IssuePlacements.Add(new IssuePlacement { IssuePlacementId = 1, IssueId = 2, PageNumber = 4 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal(4, result!.PageNumber);
    }

    [Fact]
    public async Task GetByIdAsync_MissingPlacement_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIssueAsync_MixedPlacements_ReturnsMatchingPlacementsInPageOrder()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db))
        {
            seed.IssuePlacements.AddRange(
                new IssuePlacement { IssuePlacementId = 1, IssueId = 7, PageNumber = 5 },
                new IssuePlacement { IssuePlacementId = 2, IssueId = 8, PageNumber = 1 },
                new IssuePlacement { IssuePlacementId = 3, IssueId = 7, PageNumber = 2 });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(db); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.GetByIssueAsync(7);
        // Assert
        Assert.Equal(new[] { 3, 1 }, result.Select(p => p.IssuePlacementId));
        Assert.All(result, p => Assert.Equal(7, p.IssueId));
    }

    [Fact]
    public async Task GetByIssueAsync_NoMatchingPlacements_ReturnsEmptyList()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.IssuePlacements.Add(new IssuePlacement { IssuePlacementId = 1, IssueId = 2 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.GetByIssueAsync(9);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewPlacement_PersistsPlacement()
    {
        // Arrange
        var db = NewDatabaseName(); await using var context = CreateContext(db); var repository = new IssuePlacementRepository(context);
        // Act
        await repository.AddAsync(new IssuePlacement { IssuePlacementId = 4, PageNumber = 3 });
        // Assert
        await using var read = CreateContext(db); Assert.Equal(3, (await read.IssuePlacements.FindAsync(4))!.PageNumber);
    }

    [Fact]
    public async Task UpdateAsync_ExistingPlacement_PersistsChanges()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.IssuePlacements.Add(new IssuePlacement { IssuePlacementId = 5, PageNumber = 1 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.UpdateAsync(new IssuePlacement { IssuePlacementId = 5, PageNumber = 9 });
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Equal(9, (await read.IssuePlacements.FindAsync(5))!.PageNumber);
    }

    [Fact]
    public async Task DeleteAsync_ExistingPlacement_RemovesPlacement()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.IssuePlacements.Add(new IssuePlacement { IssuePlacementId = 6 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.DeleteAsync(6);
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Null(await read.IssuePlacements.FindAsync(6));
    }

    [Fact]
    public async Task DeleteAsync_MissingPlacement_ReturnsFalse()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new IssuePlacementRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
