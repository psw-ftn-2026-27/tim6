using Games.Application.SpotSuggesting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/spot-suggestions")]
[Authorize(Roles = "explorer")]
public sealed class SpotSuggestingController : ControllerBase
{
    private readonly SpotSuggestingService _suggestingService;
    private readonly SpotSuggestingQueries _suggestingQueries;

    public SpotSuggestingController(
        SpotSuggestingService suggestingService,
        SpotSuggestingQueries suggestingQueries)
    {
        _suggestingService = suggestingService;
        _suggestingQueries = suggestingQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<MySpotSuggestionsDto>> GetMine()
    {
        return await _suggestingQueries.GetMySuggestionsAsync(User.GetUserId());
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Suggest(SuggestSpotDto suggestion)
    {
        return await _suggestingService.SuggestAsync(User.GetUserId(), suggestion);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Edit(Guid id, EditSpotDto edit)
    {
        await _suggestingService.EditAsync(User.GetUserId(), id, edit);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Withdraw(Guid id)
    {
        await _suggestingService.WithdrawAsync(User.GetUserId(), id);
        return NoContent();
    }
}
