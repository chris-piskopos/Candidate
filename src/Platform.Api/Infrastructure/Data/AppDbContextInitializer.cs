using Microsoft.EntityFrameworkCore;
using Platform.Api.Infrastructure.Data.Entities;

namespace Platform.Api.Infrastructure.Data;

public class AppDbContextInitializer(ILogger<AppDbContextInitializer> logger, AppDbContext db)
{
    private readonly ILogger<AppDbContextInitializer> logger = logger;
    private readonly AppDbContext db = db;

    public async Task InitializeAsync()
    {
        try
        {
            logger.LogInformation("Initializing Database...");

            if (db.Database.IsRelational())
                await db.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while initialising the database");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await SeedDegreesAsync();
            // Seed other data...

            db.ChangeTracker.Clear();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task SeedDegreesAsync()
    {
        if (await db.Degrees.AnyAsync()) return;

        logger.LogInformation("Seeding Degrees...");

        var degrees = new[]
        {
            new Degree { Name = "Bsc", CreationTime = DateTime.Now },
            new Degree { Name = "Msc", CreationTime = DateTime.Now },
            new Degree { Name = "PhD", CreationTime = DateTime.Now },
        };

        await db.Degrees.AddRangeAsync(degrees);
        await db.SaveChangesAsync();
    }
}
