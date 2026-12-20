using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class NotificationRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingNotification_ReturnsSavedNotification()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Notifications.Add(new Notification { NotificationId = 1, UserId = 2, Type = "Alert" }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal("Alert", result!.Type);
    }

    [Fact]
    public async Task GetByIdAsync_MissingNotification_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByUserAsync_MixedNotifications_ReturnsMatchingInDescendingIdOrder()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db))
        {
            seed.Notifications.AddRange(new Notification { NotificationId = 1, UserId = 7 }, new Notification { NotificationId = 3, UserId = 7 }, new Notification { NotificationId = 2, UserId = 8 });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetByUserAsync(7);
        // Assert
        Assert.Equal(new[] { 3, 1 }, result.Select(n => n.NotificationId));
        Assert.All(result, n => Assert.Equal(7, n.UserId));
    }

    [Fact]
    public async Task GetByUserAsync_NoMatchingNotifications_ReturnsEmptyList()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Notifications.Add(new Notification { NotificationId = 1, UserId = 2 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetByUserAsync(9);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetUnreadByUserAsync_MixedNotifications_ReturnsOnlyUnreadInDescendingIdOrder()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db))
        {
            seed.Notifications.AddRange(new Notification { NotificationId = 1, UserId = 7, IsRead = false }, new Notification { NotificationId = 3, UserId = 7, IsRead = true }, new Notification { NotificationId = 2, UserId = 7, IsRead = false }, new Notification { NotificationId = 4, UserId = 8, IsRead = false });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetUnreadByUserAsync(7);
        // Assert
        Assert.Equal(new[] { 2, 1 }, result.Select(n => n.NotificationId));
        Assert.All(result, n => Assert.False(n.IsRead));
    }

    [Fact]
    public async Task GetUnreadByUserAsync_NoUnreadNotifications_ReturnsEmptyList()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Notifications.Add(new Notification { NotificationId = 1, UserId = 7, IsRead = true }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.GetUnreadByUserAsync(7);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewNotification_PersistsNotification()
    {
        // Arrange
        var db = NewDatabaseName(); await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        await repository.AddAsync(new Notification { NotificationId = 5, UserId = 2, Type = "New" });
        // Assert
        await using var read = CreateContext(db); Assert.Equal("New", (await read.Notifications.FindAsync(5))!.Type);
    }

    [Fact]
    public async Task UpdateAsync_ExistingNotification_PersistsChanges()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Notifications.Add(new Notification { NotificationId = 6, IsRead = false }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.UpdateAsync(new Notification { NotificationId = 6, IsRead = true });
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.True((await read.Notifications.FindAsync(6))!.IsRead);
    }

    [Fact]
    public async Task DeleteAsync_ExistingNotification_RemovesNotification()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.Notifications.Add(new Notification { NotificationId = 7 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.DeleteAsync(7);
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Null(await read.Notifications.FindAsync(7));
    }

    [Fact]
    public async Task DeleteAsync_MissingNotification_ReturnsFalse()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new NotificationRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
