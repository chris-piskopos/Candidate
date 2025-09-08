using FluentValidation;

namespace Platform.Api.Infrastructure.Models;

public class DegreeDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime? Created { get; set; }
}

public class DegreeDtoValidator : AbstractValidator<DegreeDto>
{
    public DegreeDtoValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty();
    }
}
