using Exploration.Application.QuestionnaireResponding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Exploration.Api;

[ApiController]
[Route("api/exploration/questionnaires")]
[Authorize(Roles = "explorer")]
public sealed class QuestionnaireRespondingController : ControllerBase
{
    private readonly QuestionnaireRespondingService _respondingService;

    public QuestionnaireRespondingController(QuestionnaireRespondingService respondingService)
    {
        _respondingService = respondingService;
    }

    [HttpPost("{id:guid}/answer")]
    public async Task<ActionResult<Guid>> Submit(Guid id, SaveQuestionnaireAnswerDto dto)
    {
        return await _respondingService.SubmitAsync(User.GetUserId(), id, dto);
    }
}
