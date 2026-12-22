using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class FileRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task UploadForAdAsync_SetsAdAndClearsMessage()
    {
        using var context = CreateContext(NewDatabaseName());
        var result = await new FileRepository(context).UploadForAdAsync(new FileRecord { MessageId = 9 }, 4);
        Assert.Equal(4, result.AdId);
        Assert.Null(result.MessageId);
    }

    [Fact]
    public async Task UploadForMessageAsync_SetsMessageAndClearsAd()
    {
        using var context = CreateContext(NewDatabaseName());
        var result = await new FileRepository(context).UploadForMessageAsync(new FileRecord { AdId = 9 }, 4);
        Assert.Equal(4, result.MessageId);
        Assert.Null(result.AdId);
    }

    [Fact]
    public async Task GetByAdIdAsync_FiltersByAd()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Users.Add(new User { UserId = 1 });
        context.Files.AddRange(new FileRecord { AdId = 4, UploadedBy = 1 }, new FileRecord { AdId = 5, UploadedBy = 1 });
        await context.SaveChangesAsync();
        Assert.Single(await new FileRepository(context).GetByAdIdAsync(4));
    }

    [Fact]
    public async Task GetByMessageIdAsync_FiltersByMessage()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Users.Add(new User { UserId = 1 });
        context.Files.AddRange(new FileRecord { MessageId = 4, UploadedBy = 1 }, new FileRecord { MessageId = 5, UploadedBy = 1 });
        await context.SaveChangesAsync();
        Assert.Single(await new FileRepository(context).GetByMessageIdAsync(4));
    }

    [Fact]
    public async Task AddAsync_PersistsFile()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.NotEqual(0, (await new FileRepository(context).AddAsync(new FileRecord())).FileId);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new FileRepository(context).GetByIdAsync(1));
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new FileRepository(context).UpdateAsync(new FileRecord { FileId = 1 }));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.False(await new FileRepository(context).DeleteAsync(1));
    }
}
