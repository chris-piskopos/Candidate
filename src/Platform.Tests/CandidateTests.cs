using Platform.Api.Infrastructure.Data.Entities;
using Platform.Api.Infrastructure.Models;
using Platform.Api.Infrastructure.Services;

namespace Platform.Tests;

[Collection("Base Test Collection")]
public class CandidateTests(BaseTestFixture baseTestFixture)
{
    private readonly BaseTestFixture baseTestFixture = baseTestFixture;

    [Fact]
    public async Task GetCandidates_Should_Retrieve_All_Candidates()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var candidates = GetTestData();
        await db.Candidates.AddRangeAsync(candidates);
        await db.SaveChangesAsync();

        // Act
        ICandidateService candidateService = new CandidateService(db);
        var result = await candidateService.GetCandidatesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task GetCandidate_Should_Retrieve_Candidate()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var candidates = GetTestData();
        await db.Candidates.AddRangeAsync(candidates);
        await db.SaveChangesAsync();

        // Act
        ICandidateService candidateService = new CandidateService(db);
        var result = await candidateService.GetCandidateAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal(1, result?.Data?.Id);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task AddOrUpdateCandidate_Should_Create_Candidate()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var candidateDto = new CandidateDto
        {
            LastName = "LastName1",
            FirstName = "FirstName1",
            Email = "test1@test.com",
            Created = new DateTime(2025, 9, 30, 12, 0, 0)
        };

        // Act
        ICandidateService candidateService = new CandidateService(db);
        var result = await candidateService.AddOrUpdateCandidateAsync(candidateDto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal(candidateDto.LastName, result.Data?.LastName);
        Assert.Equal(candidateDto.FirstName, result.Data?.FirstName);
        Assert.Equal(candidateDto.Email, result.Data?.Email);
        Assert.Equal(candidateDto.Created, result.Data?.Created);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task AddOrUpdateCandidate_Should_Update_Candidate()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var candidates = GetTestData();
        await db.Candidates.AddRangeAsync(candidates);
        await db.SaveChangesAsync();

        var candidateDto = new CandidateDto
        {
            Id = 1,
            LastName = "UpdatedLastName",
            FirstName = "UpdatedFirstName",
            Email = "demo@demo.com",
        };

        // Act
        ICandidateService candidateService = new CandidateService(db);
        var result = await candidateService.AddOrUpdateCandidateAsync(candidateDto);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);
        Assert.Equal(candidateDto.Id, result.Data?.Id);
        Assert.Equal(candidateDto.LastName, result.Data?.LastName);
        Assert.Equal(candidateDto.FirstName, result.Data?.FirstName);
        Assert.Equal(candidateDto.Email, result.Data?.Email);

        // clear db
        db.Database.EnsureDeleted();
    }

    [Fact]
    public async Task DeleteCandidate_Should_Remove_Candidate()
    {
        // create db context
        var db = baseTestFixture.CreateAppDbContext();

        // Arrange
        var candidates = GetTestData();
        await db.Candidates.AddRangeAsync(candidates);
        await db.SaveChangesAsync();

        // Act
        ICandidateService candidateService = new CandidateService(db);
        var result = await candidateService.DeleteCandidateAsync(2);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Succeeded);

        // clear db
        db.Database.EnsureDeleted();
    }

    private static List<Candidate> GetTestData()
    {
        var candidates = new List<Candidate>
        {
            new() { Id = 1, LastName = "LastName1", FirstName = "FirstName1", Email = "test1@test.com", CreationTime = DateTime.Now },
            new() { Id = 2, LastName = "LastName2", FirstName = "FirstName2", Email = "test2@test.com", CreationTime = DateTime.Now },
        };

        return candidates;
    }
}
