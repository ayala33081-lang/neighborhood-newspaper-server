using Microsoft.EntityFrameworkCore;
using NeighborhoodNewspaper.DAL;

namespace NeighborhoodNewspaper.Tests.Repositories;

public abstract class RepositoryTestBase
{
    protected static string NewDatabaseName() => Guid.NewGuid().ToString();

    protected static MyDbContext CreateContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;
        return new MyDbContext(options);
    }
}
