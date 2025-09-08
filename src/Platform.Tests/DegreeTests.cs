using Platform.Api.Infrastructure.Data.Entities;
using Platform.Api.Infrastructure.Models;
using Platform.Api.Infrastructure.Services;

namespace Platform.Tests;

[Collection("Base Test Collection")]
public class DegreeTests(BaseTestFixture baseTestFixture)
{
    private readonly BaseTestFixture baseTestFixture = baseTestFixture;

    [Fact]
    public async Task GetDegrees_Should_Retrieve_All_Degrees()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var degrees = GetTestData();
        await db.Degrees.AddRangeAsync(degrees);
        await db.SaveChangesAsync();

        // Act
        IDegreeService degreeService = new DegreeService(db);
        var result = await degreeService.GetDegreesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task GetDegree_Should_Retrieve_Degree()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange 
        var degrees = GetTestData();
        await db.Degrees.AddRangeAsync(degrees);
        await db.SaveChangesAsync();

        // Act
        IDegreeService degreeService = new DegreeService(db);
        var result = await degreeService.GetDegreeAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal(1, result?.Data?.Id);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task AddOrUpdateDegree_Should_Create_Degree()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var degreeDto = new DegreeDto
        {
            Name = "TestDegree",
            Created = new DateTime(2025, 9, 30, 12, 0, 0)
        };

        // Act
        IDegreeService degreeService = new DegreeService(db);
        var result = await degreeService.AddOrUpdateDegreeAsync(degreeDto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal(degreeDto.Name, result.Data?.Name);
        Assert.Equal(degreeDto.Created, result.Data?.Created);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task AddOrUpdateDegree_Should_Update_Degree()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var degrees = GetTestData();
        await db.Degrees.AddRangeAsync(degrees);
        await db.SaveChangesAsync();

        var degreeDto = new DegreeDto
        {
            Id = 1,
            Name = "TestDegree",
        };

        // Act
        IDegreeService degreeService = new DegreeService(db);
        var result = await degreeService.AddOrUpdateDegreeAsync(degreeDto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal(degreeDto.Id, result.Data?.Id);
        Assert.Equal(degreeDto.Name, result.Data?.Name);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task DeleteDegree_Should_Remove_Degree()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var degrees = GetTestData();
        await db.Degrees.AddRangeAsync(degrees);
        await db.SaveChangesAsync();

        // Act  
        IDegreeService degreeService = new DegreeService(db);
        var result = await degreeService.DeleteDegreeAsync(2);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task DeleteDegrees_Should_Remove_Degrees()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var degrees = GetTestData();
        await db.Degrees.AddRangeAsync(degrees);
        await db.SaveChangesAsync();

        // Act  
        IDegreeService degreeService = new DegreeService(db);
        var result = await degreeService.DeleteDegreesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);

        // clear db
        db.Database.EnsureDeleted();
    }

    private static List<Degree> GetTestData()
    {
        var degrees = new List<Degree>
        {
            new() { Name = "Bsc", CreationTime = DateTime.Now },
            new() { Name = "Msc", CreationTime = DateTime.Now },
            new() { Name = "PhD", CreationTime = DateTime.Now },
        };

        return degrees;
    }
}
