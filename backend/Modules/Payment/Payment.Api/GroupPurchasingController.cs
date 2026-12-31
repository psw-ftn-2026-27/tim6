using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.GroupPurchasing;
using Shared.Api;

namespace Payment.Api;

[ApiController]
[Route("api/payment/group-purchases")]
[Authorize(Roles = "explorer")]
public sealed class GroupPurchasingController : ControllerBase
{
    private readonly GroupPurchasingService _groupPurchasingService;
    private readonly GroupPurchasingQueries _groupPurchasingQueries;

    public GroupPurchasingController(
        GroupPurchasingService groupPurchasingService,
        GroupPurchasingQueries groupPurchasingQueries)
    {
        _groupPurchasingService = groupPurchasingService;
        _groupPurchasingQueries = groupPurchasingQueries;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Open(OpenGroupPurchaseDto dto)
    {
        return await _groupPurchasingService.OpenAsync(User.GetUserId(), dto);
    }

    [HttpPost("{id:guid}/participants")]
    public async Task<ActionResult> AddParticipant(Guid id, AddParticipantDto dto)
    {
        await _groupPurchasingService.AddParticipantAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpPut("{id:guid}/shares/mine")]
    public async Task<ActionResult> Contribute(Guid id, ContributeDto dto)
    {
        await _groupPurchasingService.ContributeAsync(User.GetUserId(), id, dto);
        return NoContent();
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<ActionResult> Complete(Guid id)
    {
        await _groupPurchasingService.CompleteAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupPurchaseDetailsDto>> GetById(Guid id)
    {
        return await _groupPurchasingQueries.GetByIdAsync(User.GetUserId(), id);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<List<GroupPurchaseSummaryDto>>> GetMine()
    {
        return await _groupPurchasingQueries.GetMineAsync(User.GetUserId());
    }
}
