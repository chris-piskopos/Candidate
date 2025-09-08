using Platform.Api.Infrastructure.Data.Entities;
using Platform.Api.Infrastructure.Models;

namespace Platform.Api.Infrastructure.Mapping;

public static class CandidateMapping
{
    public static CandidateDto ToModel(this Candidate candidate)
    {
        return new CandidateDto
        {
            Id = candidate.Id,
            LastName = candidate.LastName!,
            FirstName = candidate.FirstName!,
            Email = candidate.Email!,
            Mobile = candidate.Mobile,
            Created = candidate.CreationTime,
            Degree = candidate.Degree?.ToModel(),
        };
    }

    public static Candidate ToEntity(this CandidateDto candidateDto, Candidate? candidate = null)
    {
        candidate ??= new Candidate();

        candidate.Id = candidateDto.Id;
        candidate.LastName = candidateDto.LastName;
        candidate.FirstName = candidateDto.FirstName;
        candidate.Email = candidateDto.Email;
        candidate.Mobile = candidateDto.Mobile;
        candidate.CV = candidateDto.CV;
        candidate.Filename = candidateDto.Filename;
        candidate.CreationTime = candidateDto.Created ?? DateTime.Now;
        candidate.DegreeId = candidateDto?.Degree?.Id;

        return candidate;
    }

    public static List<CandidateDto> ToModelList(this List<Candidate> candidates)
    {
        return [.. candidates.Select(x => x.ToModel())];
    }
}