using Microsoft.EntityFrameworkCore;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class UserRepositoryTests
{
    // בסיס נתונים חדש ונקי לכל בדיקה
    private static MyDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new MyDbContext(options);
    }

    [Fact]
    public async Task CreateCustomerAsync_ForcesRoleToCustomer()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new UserRepository(context);
        var user = new User { GoogleId = "g-1", Email = "dana@test.com", FullName = "Dana", Role = "Manager" };

        // Act
        var created = await repository.CreateCustomerAsync(user);

        // Assert
        Assert.Equal("Customer", created.Role);
        Assert.Single(context.Users);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsers()
    {
        using var context = CreateContext();
        context.Users.AddRange(new User { Email = "a" }, new User { Email = "b" });
        await context.SaveChangesAsync();
        Assert.Equal(2, (await new UserRepository(context).GetAllAsync()).Count);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext();
        Assert.Null(await new UserRepository(context).GetByIdAsync(99));
    }

    [Fact]
    public async Task AddAsync_PersistsUser()
    {
        using var context = CreateContext();
        var result = await new UserRepository(context).AddAsync(new User { Email = "a" });
        Assert.NotEqual(0, result.UserId);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesEditableFields()
    {
        using var context = CreateContext();
        context.Users.Add(new User { UserId = 1, Email = "old", FullName = "Old", Role = "Customer" });
        await context.SaveChangesAsync();
        var result = await new UserRepository(context).UpdateAsync(new User { UserId = 1, Email = "new", FullName = "New", Role = "Manager" });
        Assert.Equal(("new", "New", "Manager"), (result!.Email, result.FullName, result.Role));
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext();
        Assert.Null(await new UserRepository(context).UpdateAsync(new User { UserId = 1 }));
    }

    [Fact]
    public async Task DeleteAsync_WhenPresent_RemovesUser()
    {
        using var context = CreateContext();
        context.Users.Add(new User { UserId = 1 });
        await context.SaveChangesAsync();
        Assert.True(await new UserRepository(context).DeleteAsync(1));
        Assert.Empty(context.Users);
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        using var context = CreateContext();
        Assert.False(await new UserRepository(context).DeleteAsync(1));
    }

    [Fact]
    public async Task GetByGoogleIdAsync_ReturnsMatchingUser()
    {
        using var context = CreateContext();
        context.Users.Add(new User { GoogleId = "match" });
        await context.SaveChangesAsync();
        Assert.NotNull(await new UserRepository(context).GetByGoogleIdAsync("match"));
    }

    [Fact]
    public async Task GetByEmailAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext();
        Assert.Null(await new UserRepository(context).GetByEmailAsync("missing"));
    }
}