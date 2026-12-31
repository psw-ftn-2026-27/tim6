using Games.Application.Coins;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;

namespace Games.Api;

[ApiController]
[Route("api/games/coins")]
[Authorize(Roles = "explorer")]
public sealed class CoinsController : ControllerBase
{
    private readonly CoinsQueries _coinsQueries;

    public CoinsController(CoinsQueries coinsQueries)
    {
        _coinsQueries = coinsQueries;
    }

    [HttpGet("balance")]
    public async Task<ActionResult<CoinBalanceDto>> GetBalance()
    {
        return await _coinsQueries.GetMyBalanceAsync(User.GetUserId());
    }

    [HttpGet("history")]
    public async Task<ActionResult<PageResult<CoinChangeDto>>> GetHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        return await _coinsQueries.GetMyHistoryAsync(User.GetUserId(), page, pageSize);
    }
}
