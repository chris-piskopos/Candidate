namespace Platform.Api.Infrastructure.Data.Entities;

public class Degree : BaseEntity
{
    public string? Name { get; set; }

    public ICollection<Candidate> Candidates { get; set; } = [];
}
