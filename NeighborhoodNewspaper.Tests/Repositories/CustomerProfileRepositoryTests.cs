using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class CustomerProfileRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetAllAsync_ReturnsProfiles()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Users.Add(new User { UserId = 2 });
        context.CustomerProfiles.Add(new CustomerProfile { CustomerId = 1, UserId = 2 });
        await context.SaveChangesAsync();
        Assert.Single(await new CustomerProfileRepository(context).GetAllAsync());
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new CustomerProfileRepository(context).GetByIdAsync(1));
    }

    [Fact]
    public async Task AddAsync_PersistsProfile()
    {
        using var context = CreateContext(NewDatabaseName());
        var result = await new CustomerProfileRepository(context).AddAsync(new CustomerProfile { UserId = 3 });
        Assert.NotEqual(0, result.CustomerId);
    }

    [Fact]
    public async Task UpdateAsync_ChangesProfileWithoutChangingUserId()
    {
        using var context = CreateContext(NewDatabaseName());
        context.CustomerProfiles.Add(new CustomerProfile { CustomerId = 1, UserId = 2, BusinessName = "Old" });
        await context.SaveChangesAsync();
        var result = await new CustomerProfileRepository(context).UpdateAsync(new CustomerProfile { CustomerId = 1, UserId = 9, BusinessName = "New", IsRegular = true });
        Assert.Equal(("New", true, 2), (result!.BusinessName, result.IsRegular, result.UserId));
    }

    [Fact]
    public async Task UpdateAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new CustomerProfileRepository(context).UpdateAsync(new CustomerProfile { CustomerId = 1 }));
    }

    [Fact]
    public async Task DeleteAsync_WhenPresent_RemovesProfile()
    {
        using var context = CreateContext(NewDatabaseName());
        context.CustomerProfiles.Add(new CustomerProfile { CustomerId = 1 });
        await context.SaveChangesAsync();
        Assert.True(await new CustomerProfileRepository(context).DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_WhenMissing_ReturnsFalse()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.False(await new CustomerProfileRepository(context).DeleteAsync(1));
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsMatchingProfile()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Users.Add(new User { UserId = 7 });
        context.CustomerProfiles.Add(new CustomerProfile { UserId = 7 });
        await context.SaveChangesAsync();
        Assert.Equal(7, (await new CustomerProfileRepository(context).GetByUserIdAsync(7))!.UserId);
    }

    [Fact]
    public async Task SetRegularAsync_TogglesValue()
    {
        using var context = CreateContext(NewDatabaseName());
        context.CustomerProfiles.Add(new CustomerProfile { CustomerId = 1 });
        await context.SaveChangesAsync();
        Assert.True((await new CustomerProfileRepository(context).SetRegularAsync(1, true))!.IsRegular);
    }

    [Fact]
    public async Task SetRegularAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new CustomerProfileRepository(context).SetRegularAsync(1, true));
    }
}
