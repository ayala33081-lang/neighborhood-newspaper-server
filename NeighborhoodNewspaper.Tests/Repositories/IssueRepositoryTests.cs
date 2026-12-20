using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class IssueRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingIssue_ReturnsSavedIssue()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Issues.Add(new Issue { IssueId = 1, IssueNumber = 10, PublishDate = DateTime.UtcNow.AddDays(2) }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssueRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal(10, result!.IssueNumber);
    }

    [Fact]
    public async Task GetByIdAsync_MissingIssue_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new IssueRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new IssueRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCurrentAsync_MixedIssues_ReturnsNearestFutureIssue()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db))
        {
            seed.Issues.AddRange(
                new Issue { IssueId = 1, IssueNumber = 1, PublishDate = DateTime.UtcNow.AddDays(-1) },
                new Issue { IssueId = 2, IssueNumber = 2, PublishDate = DateTime.UtcNow.AddDays(5) },
                new Issue { IssueId = 3, IssueNumber = 3, PublishDate = DateTime.UtcNow.AddDays(2) });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(db); var repository = new IssueRepository(context);
        // Act
        var result = await repository.GetCurrentAsync();
        // Assert
        Assert.NotNull(result); Assert.Equal(3, result!.IssueNumber);
    }

    [Fact]
    public async Task GetCurrentAsync_NoFutureIssues_ReturnsNull()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db)) { seed.Issues.Add(new Issue { IssueId = 1, PublishDate = DateTime.UtcNow.AddDays(-1) }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssueRepository(context);
        // Act
        var result = await repository.GetCurrentAsync();
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_NewIssue_PersistsIssue()
    {
        // Arrange
        var db = NewDatabaseName(); await using var context = CreateContext(db); var repository = new IssueRepository(context);
        // Act
        await repository.AddAsync(new Issue { IssueId = 4, IssueNumber = 4 });
        // Assert
        await using var read = CreateContext(db); Assert.Equal(4, (await read.Issues.FindAsync(4))!.IssueNumber);
    }

    [Fact]
    public async Task UpdateAsync_ExistingIssue_PersistsChanges()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Issues.Add(new Issue { IssueId = 5, IssueNumber = 1 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssueRepository(context);
        // Act
        var result = await repository.UpdateAsync(new Issue { IssueId = 5, IssueNumber = 8 });
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Equal(8, (await read.Issues.FindAsync(5))!.IssueNumber);
    }

    [Fact]
    public async Task DeleteAsync_ExistingIssue_RemovesIssue()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Issues.Add(new Issue { IssueId = 6 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new IssueRepository(context);
        // Act
        var result = await repository.DeleteAsync(6);
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Null(await read.Issues.FindAsync(6));
    }

    [Fact]
    public async Task DeleteAsync_MissingIssue_ReturnsFalse()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new IssueRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
