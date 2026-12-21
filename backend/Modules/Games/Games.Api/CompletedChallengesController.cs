using Games.Application.CompletedChallenges;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;

namespace Games.Api;

[ApiController]
[Route("api/games/completed-challenges")]
[Authorize(Roles = "explorer")]
public sealed class CompletedChallengesController : ControllerBase
{
    private readonly CompletedChallengesQueries _completedChallengesQueries;

    public CompletedChallengesController(CompletedChallengesQueries completedChallengesQueries)
    {
        _completedChallengesQueries = completedChallengesQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<CompletedChallengeDto>>> GetMine()
    {
        return await _completedChallengesQueries.GetMyCompletedChallengesAsync(User.GetUserId());
    }
}
