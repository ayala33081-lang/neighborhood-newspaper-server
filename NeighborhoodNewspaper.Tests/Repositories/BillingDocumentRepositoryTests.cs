using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DAL.Repositories;

namespace NeighborhoodNewspaper.Tests.Repositories;

public class BillingDocumentRepositoryTests : RepositoryTestBase
{
    [Fact]
    public async Task GetByIdAsync_ExistingDocument_ReturnsSavedDocument()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingDocuments.Add(new BillingDocument { BillingDocumentId = 1, CustomerId = 2, TotalAmount = 12m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetByIdAsync(1);
        // Assert
        Assert.Equal(12m, result!.TotalAmount);
    }

    [Fact]
    public async Task GetByIdAsync_MissingDocument_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetByIdAsync(99);
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetAllAsync();
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByCustomerAsync_MixedDocuments_ReturnsMatchingInCreatedDateDescendingOrder()
    {
        // Arrange
        var db = NewDatabaseName();
        await using (var seed = CreateContext(db))
        {
            seed.BillingDocuments.AddRange(new BillingDocument { BillingDocumentId = 1, CustomerId = 7, CreatedAt = new DateTime(2024, 1, 1) }, new BillingDocument { BillingDocumentId = 3, CustomerId = 7, CreatedAt = new DateTime(2024, 3, 1) }, new BillingDocument { BillingDocumentId = 2, CustomerId = 8, CreatedAt = new DateTime(2024, 4, 1) });
            await seed.SaveChangesAsync();
        }
        await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetByCustomerAsync(7);
        // Assert
        Assert.Equal(new[] { 3, 1 }, result.Select(d => d.BillingDocumentId));
        Assert.All(result, d => Assert.Equal(7, d.CustomerId));
    }

    [Fact]
    public async Task GetByCustomerAsync_NoMatchingDocuments_ReturnsEmptyList()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingDocuments.Add(new BillingDocument { BillingDocumentId = 1, CustomerId = 2 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetByCustomerAsync(9);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIssueAsync_MixedDocuments_ReturnsOnlyMatchingDocuments()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingDocuments.AddRange(new BillingDocument { BillingDocumentId = 1, IssueId = 7 }, new BillingDocument { BillingDocumentId = 2, IssueId = 8 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetByIssueAsync(7);
        // Assert
        var document = Assert.Single(result); Assert.Equal(1, document.BillingDocumentId);
    }

    [Fact]
    public async Task GetByIssueAsync_NoMatchingDocuments_ReturnsEmptyList()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.GetByIssueAsync(9);
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddAsync_NewDocument_PersistsDocument()
    {
        // Arrange
        var db = NewDatabaseName(); await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        await repository.AddAsync(new BillingDocument { BillingDocumentId = 4, TotalAmount = 5m });
        // Assert
        await using var read = CreateContext(db); Assert.Equal(5m, (await read.BillingDocuments.FindAsync(4))!.TotalAmount);
    }

    [Fact]
    public async Task UpdateAsync_ExistingDocument_PersistsChanges()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingDocuments.Add(new BillingDocument { BillingDocumentId = 5, TotalAmount = 1m }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.UpdateAsync(new BillingDocument { BillingDocumentId = 5, TotalAmount = 8m });
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Equal(8m, (await read.BillingDocuments.FindAsync(5))!.TotalAmount);
    }

    [Fact]
    public async Task DeleteAsync_ExistingDocument_RemovesDocument()
    {
        // Arrange
        var db = NewDatabaseName(); await using (var seed = CreateContext(db)) { seed.BillingDocuments.Add(new BillingDocument { BillingDocumentId = 6 }); await seed.SaveChangesAsync(); }
        await using var context = CreateContext(db); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.DeleteAsync(6);
        // Assert
        Assert.True(result); await using var read = CreateContext(db); Assert.Null(await read.BillingDocuments.FindAsync(6));
    }

    [Fact]
    public async Task DeleteAsync_MissingDocument_ReturnsFalse()
    {
        // Arrange
        await using var context = CreateContext(NewDatabaseName()); var repository = new BillingDocumentRepository(context);
        // Act
        var result = await repository.DeleteAsync(404);
        // Assert
        Assert.False(result);
    }
}
