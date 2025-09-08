using Platform.Api.Infrastructure.Models;
using Platform.Shared.Models;

namespace Platform.Api.Infrastructure.Services;

public interface IDegreeService
{
    Task<List<DegreeDto>> GetDegreesAsync(CancellationToken ct = default);
    Task<Result<DegreeDto>> GetDegreeAsync(int id, CancellationToken ct = default);
    Task<Result<DegreeDto>> AddOrUpdateDegreeAsync(DegreeDto degreeDto);
    Task<Result> DeleteDegreeAsync(int id);
    Task<Result> DeleteDegreesAsync();
}
