using Platform.Api.Infrastructure.Models;
using Platform.Shared.Models;

namespace Platform.Api.Infrastructure.Services;

public interface ICandidateService
{
    Task<List<CandidateDto>> GetCandidatesAsync(CancellationToken ct = default);
    Task<Result<CandidateDto>> GetCandidateAsync(int id, CancellationToken ct = default);
    Task<Result<CandidateDto>> AddOrUpdateCandidateAsync(CandidateDto candidateDto);
    Task<Result> DeleteCandidateAsync(int id);
    Task<Result> UploadFileAsync(int id, IFormFile file);
}
