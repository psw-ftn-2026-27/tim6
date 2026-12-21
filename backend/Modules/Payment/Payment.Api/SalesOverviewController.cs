using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.SalesOverview;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/sales")]
[Authorize(Roles = "explorer")]
public sealed class SalesOverviewController : ControllerBase
{
    private readonly SalesOverviewQueries _salesOverviewQueries;

    public SalesOverviewController(SalesOverviewQueries salesOverviewQueries)
    {
        _salesOverviewQueries = salesOverviewQueries;
    }

    [HttpGet("mine")]
    public async Task<ActionResult<SalesOverviewDto>> GetMine()
    {
        return await _salesOverviewQueries.GetMineAsync(User.GetUserId());
    }
}
