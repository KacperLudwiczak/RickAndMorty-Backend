namespace RickAndMortyBackend.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using RickAndMortyBackend.Api.Services;

[ApiController]
[Route("")]
public class BackendController : ControllerBase
{
    private readonly IBackendService _service;

    public BackendController(IBackendService service)
    {
        _service = service;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term, [FromQuery] int? limit)
    {
        if (string.IsNullOrWhiteSpace(term))
            return BadRequest("Search term is required.");

        var results = await _service.SearchAsync(term, limit);
        return Ok(results);
    }

    [HttpGet("top-pairs")]
    public async Task<IActionResult> GetTopPairs([FromQuery] int? min, [FromQuery] int? max, [FromQuery] int limit = 20)
    {
        var results = await _service.GetTopPairsAsync(min, max, limit);
        return Ok(results);
    }
}