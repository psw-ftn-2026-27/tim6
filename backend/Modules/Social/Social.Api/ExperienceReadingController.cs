using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Social.Application.ExperienceReading;

namespace Social.Api;

[ApiController]
[Route("api/social/experiences")]
[Authorize]
public sealed class ExperienceReadingController : ControllerBase
{
    private readonly ExperienceReadingQueries _readingQueries;

    public ExperienceReadingController(ExperienceReadingQueries readingQueries)
    {
        _readingQueries = readingQueries;
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ExperienceDto>> GetById(Guid id)
    {
        return await _readingQueries.GetExperienceAsync(id);
    }
}
