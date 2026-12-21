using Games.Application.ExplorerExperiences;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/explorer-experiences")]
[Authorize(Roles = "explorer")]
public sealed class ExplorerExperiencesController : ControllerBase
{
    private readonly ExplorerExperiencesQueries _experiencesQueries;

    public ExplorerExperiencesController(ExplorerExperiencesQueries experiencesQueries)
    {
        _experiencesQueries = experiencesQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<ExplorerLevelDto>> GetMine()
    {
        return await _experiencesQueries.GetMyLevelAsync(User.GetUserId());
    }
}
