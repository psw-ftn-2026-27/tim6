using Exploration.Application.QuestionnaireAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/questionnaires")]
[Authorize(Roles = "explorer")]
public sealed class QuestionnaireAuthoringController : ControllerBase
{
    private readonly QuestionnaireAuthoringService _authoringService;
    private readonly QuestionnaireAuthoringQueries _authoringQueries;

    public QuestionnaireAuthoringController(
        QuestionnaireAuthoringService authoringService,
        QuestionnaireAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateQuestionnaireDto dto)
    {
        return await _authoringService.CreateAsync(User.GetUserId(), dto);
    }

    [HttpPost("{id:guid}/publish")]
    public async Task<ActionResult> Publish(Guid id)
    {
        await _authoringService.PublishAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:guid}/close")]
    public async Task<ActionResult> Close(Guid id)
    {
        await _authoringService.CloseAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _authoringService.DeleteAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<QuestionnaireDto>>> GetMine()
    {
        return await _authoringQueries.GetMineAsync(User.GetUserId());
    }

    [HttpGet("{id:guid}/results")]
    public async Task<ActionResult<QuestionnaireResultsDto>> GetResults(Guid id)
    {
        return await _authoringQueries.GetResultsAsync(id, User.GetUserId());
    }

    [HttpGet("{id:guid}/tour-suggestion")]
    public async Task<ActionResult<TourSuggestionDto>> GetTourSuggestion(Guid id)
    {
        return await _authoringQueries.GetTourSuggestionAsync(id, User.GetUserId());
    }
}
