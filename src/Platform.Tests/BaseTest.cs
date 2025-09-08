using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Platform.Api.Infrastructure.Data;

namespace Platform.Tests;

public class BaseTestFixture : IDisposable
{
    public BaseTestFixture()
    {
        // Add common code...
    }

    public AppDbContext CreateAppDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
                .EnableSensitiveDataLogging(true)
                .UseInMemoryDatabase(new Guid().ToString())
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

        return new AppDbContext(options);
    }

    public void Dispose()
    {
        // Dispose something...
        GC.SuppressFinalize(this);
    }
}

[CollectionDefinition("Base Test Collection")]
public class BaseTestCollection : ICollectionFixture<BaseTestFixture>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}
