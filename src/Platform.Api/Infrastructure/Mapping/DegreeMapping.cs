using Platform.Api.Infrastructure.Data.Entities;
using Platform.Api.Infrastructure.Models;

namespace Platform.Api.Infrastructure.Mapping;

public static class DegreeMapping
{
    public static DegreeDto ToModel(this Degree degree)
    {
        return new DegreeDto
        {
            Id = degree.Id,
            Name = degree.Name!,
            Created = degree.CreationTime
        };
    }

    public static Degree ToEntity(this DegreeDto degreeDto, Degree? degree = null)
    {
        degree ??= new Degree();

        degree.Id = degreeDto.Id;
        degree.Name = degreeDto.Name;
        degree.CreationTime = degreeDto.Created ?? DateTime.Now;

        return degree;
    }

    public static List<DegreeDto> ToModelList(this List<Degree> degrees)
    {
        return [.. degrees.Select(x => x.ToModel())];
    }
}