namespace Platform.Api.Infrastructure.Data.Entities;

public class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreationTime { get; set; } = DateTime.Now;
}
