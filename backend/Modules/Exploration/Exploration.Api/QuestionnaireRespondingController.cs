using Exploration.Application.QuestionnaireResponding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/questionnaires")]
[Authorize(Roles = "explorer")]
public sealed class QuestionnaireRespondingController : ControllerBase
{
    private readonly QuestionnaireRespondingService _respondingService;
    private readonly QuestionnaireRespondingQueries _respondingQueries;

    public QuestionnaireRespondingController(
        QuestionnaireRespondingService respondingService,
        QuestionnaireRespondingQueries respondingQueries)
    {
        _respondingService = respondingService;
        _respondingQueries = respondingQueries;
    }

    [HttpPost("{id:guid}/answer")]
    public async Task<ActionResult<Guid>> Submit(Guid id, SaveQuestionnaireAnswerDto dto)
    {
        return await _respondingService.SubmitAsync(User.GetUserId(), id, dto);
    }

    [HttpPut("{id:guid}/answer")]
    public async Task<ActionResult> Update(Guid id, SaveQuestionnaireAnswerDto dto)
    {
        await _respondingService.UpdateAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/answer")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _respondingService.DeleteAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet("published")]
    public async Task<ActionResult<PageResult<PublishedQuestionnaireDto>>> GetPublished([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _respondingQueries.GetPublishedAsync(User.GetUserId(), page, pageSize);
    }

    [HttpGet("published/{id:guid}")]
    public async Task<ActionResult<OpenQuestionnaireDto>> Get(Guid id)
    {
        return await _respondingQueries.GetAsync(id, User.GetUserId());
    }
}
