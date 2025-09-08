using Microsoft.AspNetCore.Mvc;
using Platform.Api.Infrastructure.Models;
using Platform.Api.Infrastructure.Services;

namespace Platform.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class DegreesController(IDegreeService degreeService) : ControllerBase
{
    private readonly IDegreeService degreeService = degreeService;

    [HttpGet()]
    public async Task<IActionResult> GetDegrees(CancellationToken ct)
    {
        var result = await degreeService.GetDegreesAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDegree(int id, CancellationToken ct)
    {
        var result = await degreeService.GetDegreeAsync(id, ct);
        return result.Succeeded ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    [HttpPost()]
    public async Task<IActionResult> CreateDegree([FromBody] DegreeDto degreeDto)
    {
        var result = await degreeService.AddOrUpdateDegreeAsync(degreeDto);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetDegree), new { id = result.Data?.Id }, result.Data)
            : NotFound(result.ErrorMessage);
    }

    [HttpPut()]
    public async Task<IActionResult> UpdateDegree([FromBody] DegreeDto degreeDto)
    {
        var result = await degreeService.AddOrUpdateDegreeAsync(degreeDto);
        return result.Succeeded ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    [HttpDelete()]
    public async Task<IActionResult> DeleteDegrees()
    {
        var result = await degreeService.DeleteDegreesAsync();
        return result.Succeeded ? Ok() : NotFound(result.ErrorMessage);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDegree(int id)
    {
        var result = await degreeService.DeleteDegreeAsync(id);
        return result.Succeeded ? Ok() : NotFound(result.ErrorMessage);
    }
}
