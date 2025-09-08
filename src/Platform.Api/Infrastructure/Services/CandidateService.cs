using Microsoft.EntityFrameworkCore;
using Platform.Shared.Models;
using Platform.Api.Infrastructure.Data;
using Platform.Api.Infrastructure.Data.Entities;
using Platform.Api.Infrastructure.Mapping;
using Platform.Api.Infrastructure.Models;

namespace Platform.Api.Infrastructure.Services;

public class CandidateService(AppDbContext db) : ICandidateService
{
    private readonly AppDbContext db = db;

    public async Task<List<CandidateDto>> GetCandidatesAsync(CancellationToken ct = default)
    {
        List<CandidateDto> result = [];

        var candidates = await db.Candidates
            .Include(x => x.Degree)
            .AsNoTracking()
            .ToListAsync(ct);

        if (candidates != null && candidates.Count > 0)
            result = candidates.ToModelList();

        return result;
    }

    public async Task<Result<CandidateDto>> GetCandidateAsync(int id, CancellationToken ct = default)
    {
        var candidate = await db.Candidates
            .Include(x => x.Degree)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (candidate == null)
            return await Result<CandidateDto>.FailureAsync($"Candidate with id: {id} not found");

        var result = candidate.ToModel();
        return await Result<CandidateDto>.SuccessAsync(result);
    }

    public async Task<Result<CandidateDto>> AddOrUpdateCandidateAsync(CandidateDto candidateDto)
    {
        Candidate? candidate;
        if (candidateDto.Id > 0)
        {
            // Update
            candidate = await db.Candidates.FindAsync(candidateDto.Id);
            if (candidate == null)
                return await Result<CandidateDto>.FailureAsync("Candidate not found");
            candidate = candidateDto.ToEntity(candidate);
            db.Candidates.Update(candidate);
        }
        else
        {
            // Add
            candidate = candidateDto.ToEntity();
            await db.Candidates.AddAsync(candidate);
        }
        await db.SaveChangesAsync();
        return await Result<CandidateDto>.SuccessAsync(candidate.ToModel());
    }

    public async Task<Result> DeleteCandidateAsync(int id)
    {
        var candidate = await db.Candidates.FindAsync(id);

        if (candidate == null)
            return await Result.FailureAsync($"Candidate with id: {id} not found");

        db.Candidates.Remove(candidate);
        await db.SaveChangesAsync();

        return await Result.SuccessAsync();
    }

    public async Task<Result> UploadFileAsync(int id, IFormFile file)
    {
        var result = await GetCandidateAsync(id);
        if (!result.Succeeded) return result;

        using var memoryStream = new MemoryStream();

        await file.CopyToAsync(memoryStream);

        // Upload the file if less than 700 KB
        if (memoryStream.Length < 716800)
        {
            var candidate = result.Data!.ToEntity();
            candidate.CV = memoryStream.ToArray();
            candidate.Filename = file.FileName;

            db.Candidates.Update(candidate);
            await db.SaveChangesAsync();

            return await Result.SuccessAsync();
        }

        return await Result.FailureAsync("The file is too large");
    }
}
