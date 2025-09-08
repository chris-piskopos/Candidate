using Microsoft.AspNetCore.Mvc;
using Platform.Api.Infrastructure.Models;
using Platform.Api.Infrastructure.Services;

namespace Platform.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CandidatesController(ICandidateService candidateService) : ControllerBase
{
    private readonly ICandidateService candidateService = candidateService;

    [HttpGet()]
    public async Task<IActionResult> GetCandidates(CancellationToken ct)
    {
        var result = await candidateService.GetCandidatesAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCandidate(int id, CancellationToken ct)
    {
        var result = await candidateService.GetCandidateAsync(id, ct);
        return result.Succeeded ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    [HttpPost()]
    public async Task<IActionResult> CreateCandidate([FromBody] CandidateDto candidateDto)
    {
        var result = await candidateService.AddOrUpdateCandidateAsync(candidateDto);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetCandidate), new { id = result.Data?.Id }, result.Data)
            : NotFound(result.ErrorMessage);
    }

    [HttpPut()]
    public async Task<IActionResult> UpdateCandidate([FromBody] CandidateDto candidateDto)
    {
        var result = await candidateService.AddOrUpdateCandidateAsync(candidateDto);
        return result.Succeeded ? Ok(result.Data) : NotFound(result.ErrorMessage);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCandidate(int id)
    {
        var result = await candidateService.DeleteCandidateAsync(id);
        return result.Succeeded ? Ok() : NotFound(result.ErrorMessage);
    }

    [HttpPost("{id}/upload")]
    public async Task<IActionResult> UploadFile(int id, [FromForm] IFormFile file)
    {
        var result = await candidateService.UploadFileAsync(id, file);
        return result.Succeeded ? Ok() : NotFound(result.ErrorMessage);
    }
}
