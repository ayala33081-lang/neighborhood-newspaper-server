using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class AdStatusHistoryRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task LogChangeAsync_StoresFieldsAndUtcTimestamp()
    {
        using var context = CreateContext(NewDatabaseName());
        var before = DateTime.UtcNow;
        var result = await new AdStatusHistoryRepository(context).LogChangeAsync(3, "Old", "New", 7);
        var after = DateTime.UtcNow;
        Assert.Equal((3, "Old", "New", 7), (result.AdId, result.OldStatus, result.NewStatus, result.ChangedBy));
        Assert.InRange(result.ChangedAt, before, after);
    }

    [Fact]
    public async Task GetByAdIdAsync_ReturnsOnlyAdRowsAscending()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Users.Add(new User { UserId = 7 });
        context.AdStatusHistories.AddRange(
            new AdStatusHistory { AdId = 4, ChangedBy = 7, ChangedAt = new DateTime(2024, 2, 1) },
            new AdStatusHistory { AdId = 4, ChangedBy = 7, ChangedAt = new DateTime(2024, 1, 1) },
            new AdStatusHistory { AdId = 5, ChangedBy = 7, ChangedAt = new DateTime(2024, 1, 1) });
        await context.SaveChangesAsync();
        var result = await new AdStatusHistoryRepository(context).GetByAdIdAsync(4);
        Assert.Equal(new[] { new DateTime(2024, 1, 1), new DateTime(2024, 2, 1) }, result.Select(h => h.ChangedAt));
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new AdStatusHistoryRepository(context).GetByIdAsync(1));
    }

    [Fact]
    public async Task AddAsync_PersistsHistory()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.NotEqual(0, (await new AdStatusHistoryRepository(context).AddAsync(new AdStatusHistory())).AdStatusHistoryId);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenMissing()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.False(await new AdStatusHistoryRepository(context).DeleteAsync(1));
    }
}
