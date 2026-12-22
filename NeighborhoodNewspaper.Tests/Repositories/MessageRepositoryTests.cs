using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class MessageRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task AddAsync_SetsSentAtAndClearsReadAt()
    {
        using var context = CreateContext(NewDatabaseName());
        var before = DateTime.UtcNow;
        var result = await new MessageRepository(context).AddAsync(new Message { ReadAt = DateTime.UtcNow.AddDays(-1) });
        Assert.InRange(result.SentAt, before, DateTime.UtcNow);
        Assert.Null(result.ReadAt);
    }

    [Fact]
    public async Task MarkAsReadAsync_SetsReadAtOnlyOnce()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Messages.Add(new Message { MessageId = 1 });
        await context.SaveChangesAsync();
        var repository = new MessageRepository(context);
        var first = (await repository.MarkAsReadAsync(1))!.ReadAt;
        var second = (await repository.MarkAsReadAsync(1))!.ReadAt;
        Assert.NotNull(first);
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task MarkAsReadAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new MessageRepository(context).MarkAsReadAsync(1));
    }

    [Fact]
    public async Task MarkThreadAsReadAsync_MarksOnlyUnreadMessagesNotSentByReader()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Messages.AddRange(
            new Message { ThreadId = 2, SenderId = 1 },
            new Message { ThreadId = 2, SenderId = 2 },
            new Message { ThreadId = 2, SenderId = 3, ReadAt = DateTime.UtcNow },
            new Message { ThreadId = 3, SenderId = 3 });
        await context.SaveChangesAsync();
        var count = await new MessageRepository(context).MarkThreadAsReadAsync(2, 2);
        Assert.Equal(1, count);
        Assert.NotNull(context.Messages.Single(m => m.SenderId == 1).ReadAt);
        Assert.Null(context.Messages.Single(m => m.SenderId == 2).ReadAt);
    }

    [Fact]
    public async Task CountUnreadByThreadAsync_ExcludesOwnMessages()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Messages.AddRange(new Message { ThreadId = 2, SenderId = 1 }, new Message { ThreadId = 2, SenderId = 2 });
        await context.SaveChangesAsync();
        Assert.Equal(1, await new MessageRepository(context).CountUnreadByThreadAsync(2, 2));
    }

    [Fact]
    public async Task CountUnreadForCustomerAsync_CountsAcrossCustomerThreads()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Threads.AddRange(new MessageThread { ThreadId = 10, CustomerId = 7 }, new MessageThread { ThreadId = 11, CustomerId = 7 }, new MessageThread { ThreadId = 12, CustomerId = 8 });
        context.Messages.AddRange(new Message { ThreadId = 10, SenderId = 1 }, new Message { ThreadId = 11, SenderId = 1 }, new Message { ThreadId = 12, SenderId = 1 });
        await context.SaveChangesAsync();
        Assert.Equal(2, await new MessageRepository(context).CountUnreadForCustomerAsync(7, 2));
    }

    [Fact]
    public async Task GetByThreadIdAsync_ReturnsMessagesInSentOrder()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Users.Add(new User { UserId = 1 });
        context.Threads.Add(new MessageThread { ThreadId = 2 });
        context.Messages.AddRange(new Message { ThreadId = 2, SenderId = 1, SentAt = new DateTime(2024, 2, 1) }, new Message { ThreadId = 2, SenderId = 1, SentAt = new DateTime(2024, 1, 1) });
        await context.SaveChangesAsync();
        var result = await new MessageRepository(context).GetByThreadIdAsync(2);
        Assert.Equal(new DateTime(2024, 1, 1), result[0].SentAt);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new MessageRepository(context).GetByIdAsync(1));
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new MessageRepository(context).UpdateAsync(new Message { MessageId = 1 }));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.False(await new MessageRepository(context).DeleteAsync(1));
    }
}
