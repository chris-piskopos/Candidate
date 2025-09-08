using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Platform.Api.Infrastructure.Data.Entities;

namespace Platform.Api.Infrastructure.Data.Configurations;

public class DegreeConfiguration : IEntityTypeConfiguration<Degree>
{
    public void Configure(EntityTypeBuilder<Degree> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).IsRequired();

        builder.HasMany(x => x.Candidates)
            .WithOne(x => x.Degree)
            .HasForeignKey(x => x.DegreeId)
            .IsRequired(false);
    }
}
