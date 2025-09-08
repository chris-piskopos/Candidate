using Microsoft.EntityFrameworkCore;
using Platform.Shared.Models;
using Platform.Api.Infrastructure.Data;
using Platform.Api.Infrastructure.Data.Entities;
using Platform.Api.Infrastructure.Mapping;
using Platform.Api.Infrastructure.Models;

namespace Platform.Api.Infrastructure.Services;

public class DegreeService(AppDbContext db) : IDegreeService
{
    private readonly AppDbContext db = db;

    public async Task<List<DegreeDto>> GetDegreesAsync(CancellationToken ct = default)
    {
        List<DegreeDto> result = [];
        var degrees = await db.Degrees.AsNoTracking().ToListAsync(ct);

        if (degrees != null && degrees.Count > 0)
            result = degrees.ToModelList();

        return result;
    }

    public async Task<Result<DegreeDto>> GetDegreeAsync(int id, CancellationToken ct = default)
    {
        var degree = await db.Degrees.FindAsync([id, ct], cancellationToken: ct);

        if (degree == null)
            return await Result<DegreeDto>.FailureAsync($"Degree with id: {id} not found");

        var result = degree.ToModel();
        return await Result<DegreeDto>.SuccessAsync(result);
    }

    public async Task<Result<DegreeDto>> AddOrUpdateDegreeAsync(DegreeDto degreeDto)
    {
        Degree? degree;
        if (degreeDto.Id > 0)
        {
            // Update
            degree = await db.Degrees.FindAsync(degreeDto.Id);
            if (degree == null)
                return await Result<DegreeDto>.FailureAsync("Degree not found");
            degree = degreeDto.ToEntity(degree);
            db.Degrees.Update(degree);
        }
        else
        {
            // Add
            degree = degreeDto.ToEntity();
            await db.Degrees.AddAsync(degree);
        }
        await db.SaveChangesAsync();
        return await Result<DegreeDto>.SuccessAsync(degree.ToModel());
    }

    public async Task<Result> DeleteDegreeAsync(int id)
    {
        var degree = await db.Degrees.FindAsync(id);

        if (degree == null)
            return await Result.FailureAsync($"Degree with id: {id} not found");

        db.Degrees.Remove(degree);
        await db.SaveChangesAsync();

        return await Result.SuccessAsync();
    }

    public async Task<Result> DeleteDegreesAsync()
    {
        var degrees = await db.Degrees.Where(x => !x.Candidates.Any()).ToListAsync();

        if (degrees != null && degrees.Count > 0)
        {
            db.Degrees.RemoveRange(degrees);
            await db.SaveChangesAsync();
        }
        else
            return await Result.FailureAsync();

        return await Result.SuccessAsync();
    }
}
