using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class ThreadRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task CreateAdThreadAsync_CreatesAdThread()
    {
        using var context = CreateContext(NewDatabaseName());
        var result = await new ThreadRepository(context).CreateAdThreadAsync(2, 8);
        Assert.Equal(("Ad", 2, 8), (result.Type, result.CustomerId, result.AdId));
    }

    [Fact]
    public async Task GetOrCreateGeneralThreadAsync_CreatesOnlyOneThread()
    {
        using var context = CreateContext(NewDatabaseName());
        var repository = new ThreadRepository(context);
        var first = await repository.GetOrCreateGeneralThreadAsync(2);
        var second = await repository.GetOrCreateGeneralThreadAsync(2);
        Assert.Equal(first.ThreadId, second.ThreadId);
        Assert.Equal(1, context.Threads.Count());
        Assert.Equal("General", first.Type);
    }

    [Fact]
    public async Task GetByAdIdAsync_ReturnsOnlyAdThread()
    {
        using var context = CreateContext(NewDatabaseName());
        context.CustomerProfiles.Add(new CustomerProfile { CustomerId = 1 });
        context.Threads.AddRange(new MessageThread { CustomerId = 1, AdId = 4, Type = "Ad" }, new MessageThread { CustomerId = 1, AdId = 4, Type = "General" });
        await context.SaveChangesAsync();
        var result = await new ThreadRepository(context).GetByAdIdAsync(4);
        Assert.Equal("Ad", result!.Type);
    }

    [Fact]
    public async Task GetGeneralByCustomerIdAsync_ReturnsGeneralThread()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Threads.AddRange(new MessageThread { CustomerId = 3, Type = "General" }, new MessageThread { CustomerId = 3, Type = "Ad", AdId = 1 });
        await context.SaveChangesAsync();
        Assert.Equal("General", (await new ThreadRepository(context).GetGeneralByCustomerIdAsync(3))!.Type);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new ThreadRepository(context).GetByIdAsync(1));
    }

    [Fact]
    public async Task AddAsync_PersistsThread()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.NotEqual(0, (await new ThreadRepository(context).AddAsync(new MessageThread())).ThreadId);
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new ThreadRepository(context).UpdateAsync(new MessageThread { ThreadId = 1 }));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.False(await new ThreadRepository(context).DeleteAsync(1));
    }
}
