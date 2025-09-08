namespace Platform.Api.Configuration;

public class ApplicationSettings
{
    public required string Name { get; set; }
    public bool InMemoryDB { get; set; }
    public bool InitializeData { get; set; }
    public bool SeedData { get; set; }
}
