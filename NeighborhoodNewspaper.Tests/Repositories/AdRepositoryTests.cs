using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;
using Xunit;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class AdRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task SubmitAsync_ForcesReadySubmittedAndNotFiller()
    {
        using var context = CreateContext(NewDatabaseName());
        var result = await new AdRepository(context).SubmitAsync(new Ad { Track = "Wrong", Status = "Draft", IsFiller = true });
        Assert.Equal(("Ready", "Submitted", false), (result.Track, result.Status, result.IsFiller));
    }

    [Fact]
    public async Task ResubmitAsync_CopiesSourceFieldsAndResetsPrice()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Ads.Add(new Ad { AdId = 4, CustomerId = 2, SizeId = 3, PreferredPlacementId = 5, Text = "Copy", ActualPrice = 12 });
        await context.SaveChangesAsync();
        var result = await new AdRepository(context).ResubmitAsync(4);
        Assert.Equal((2, 3, 5, "Copy", 4, 0m), (result!.CustomerId, result.SizeId, result.PreferredPlacementId, result.Text, result.SourceAdId, result.ActualPrice));
        Assert.Equal(("Ready", "Submitted", false), (result.Track, result.Status, result.IsFiller));
    }

    [Fact]
    public async Task ResubmitAsync_WhenSourceMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new AdRepository(context).ResubmitAsync(1));
    }

    [Fact]
    public async Task AddAsync_PersistsAd()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.NotEqual(0, (await new AdRepository(context).AddAsync(new Ad())).AdId);
    }

    [Fact]
    public async Task GetByCustomerIdAsync_ReturnsOnlyCustomerAdsDescending()
    {
        using var context = CreateContext(NewDatabaseName());
        context.AdSizes.Add(new AdSize { SizeId = 1 });
        context.Ads.AddRange(new Ad { AdId = 1, CustomerId = 8, SizeId = 1 }, new Ad { AdId = 3, CustomerId = 8, SizeId = 1 }, new Ad { AdId = 2, CustomerId = 9, SizeId = 1 });
        await context.SaveChangesAsync();
        var result = await new AdRepository(context).GetByCustomerIdAsync(8);
        Assert.Equal(new[] { 3, 1 }, result.Select(a => a.AdId));
    }

    [Fact]
    public async Task GetByCustomerAndStatusAsync_FiltersBothValues()
    {
        using var context = CreateContext(NewDatabaseName());
        context.AdSizes.Add(new AdSize { SizeId = 1 });
        context.Ads.AddRange(new Ad { CustomerId = 8, SizeId = 1, Status = "Ready" }, new Ad { CustomerId = 8, SizeId = 1, Status = "Draft" }, new Ad { CustomerId = 9, SizeId = 1, Status = "Ready" });
        await context.SaveChangesAsync();
        Assert.Single(await new AdRepository(context).GetByCustomerAndStatusAsync(8, "Ready"));
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenPresent_ChangesStatus()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Ads.Add(new Ad { AdId = 1, Status = "Old" });
        await context.SaveChangesAsync();
        Assert.Equal("New", (await new AdRepository(context).UpdateStatusAsync(1, "New"))!.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new AdRepository(context).UpdateStatusAsync(1, "New"));
    }

    [Fact]
    public async Task SetActualPriceAsync_WhenPresent_ChangesPrice()
    {
        using var context = CreateContext(NewDatabaseName());
        context.Ads.Add(new Ad { AdId = 1 });
        await context.SaveChangesAsync();
        Assert.Equal(4.5m, (await new AdRepository(context).SetActualPriceAsync(1, 4.5m))!.ActualPrice);
    }

    [Fact]
    public async Task SetActualPriceAsync_WhenMissing_ReturnsNull()
    {
        using var context = CreateContext(NewDatabaseName());
        Assert.Null(await new AdRepository(context).SetActualPriceAsync(1, 4.5m));
    }
}
