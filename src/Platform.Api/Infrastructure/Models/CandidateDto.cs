using FluentValidation;

namespace Platform.Api.Infrastructure.Models;

public class CandidateDto
{
    public int Id { get; set; }

    public required string LastName { get; set; }
    public required string FirstName { get; set; }
    public required string Email { get; set; }
    public string? Mobile { get; set; }

    public byte[]? CV { get; set; }
    public string? Filename { get; set; }
    public DateTime? Created { get; set; }

    public DegreeDto? Degree { get; set; }
}

public class CandidateDtoValidator : AbstractValidator<CandidateDto>
{
    public CandidateDtoValidator()
    {
        RuleFor(x => x.LastName).NotNull().NotEmpty();
        RuleFor(x => x.FirstName).NotNull().NotEmpty();
        RuleFor(x => x.Email).NotNull().NotEmpty().EmailAddress();
        RuleFor(x => x.Mobile)
            .Matches(@"^\+30[2-9][0-9]{9}$")
            .MinimumLength(10)
            .When(x => !string.IsNullOrWhiteSpace(x.Mobile))
            .WithMessage("Invalid mobile number");
    }
}
