namespace Platform.Api.Infrastructure.Data.Entities;

public class Candidate : BaseEntity
{
    public string? LastName { get; set; }
    public string? FirstName { get; set; }
    public string? Email { get; set; }
    public string? Mobile { get; set; }

    public byte[]? CV { get; set; }
    public string? Filename { get; set; }

    public int? DegreeId { get; set; }
    public Degree Degree { get; set; } = null!;
}
