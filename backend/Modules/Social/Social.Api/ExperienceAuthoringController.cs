using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.ExperienceAuthoring;

namespace Social.Api;

[ApiController]
[Route("api/social/experiences")]
[Authorize(Roles = "explorer")]
public sealed class ExperienceAuthoringController : ControllerBase
{
    private readonly ExperienceAuthoringService _authoringService;
    private readonly ExperienceAuthoringQueries _authoringQueries;

    public ExperienceAuthoringController(
        ExperienceAuthoringService authoringService,
        ExperienceAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Publish(PublishExperienceDto dto)
    {
        return await _authoringService.PublishExperienceAsync(User.GetUserId(), dto);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<MyExperienceDto>>> GetMine()
    {
        return await _authoringQueries.GetMyExperiencesAsync(User.GetUserId());
    }

    [HttpGet("mine/statistics")]
    public async Task<ActionResult<MyExperienceStatisticsDto>> GetMyStatistics()
    {
        return await _authoringQueries.GetMyExperienceStatisticsAsync(User.GetUserId());
    }

    [HttpGet("tours-open-for-writing")]
    public async Task<ActionResult<List<TourOpenForWritingDto>>> GetToursOpenForWriting()
    {
        return await _authoringQueries.GetToursOpenForWritingAsync(User.GetUserId());
    }
}
