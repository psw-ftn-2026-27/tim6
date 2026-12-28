using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Social.Application.TripAuthoring;

namespace Social.Api;

[ApiController]
[Route("api/social/trips")]
[Authorize(Roles = "explorer")]
public sealed class TripAuthoringController : ControllerBase
{
    private readonly TripAuthoringService _authoringService;

    public TripAuthoringController(TripAuthoringService authoringService)
    {
        _authoringService = authoringService;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateTripDto dto)
    {
        return await _authoringService.CreateAsync(User.GetUserId(), dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateTripDto dto)
    {
        await _authoringService.UpdateAsync(id, User.GetUserId(), dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _authoringService.DeleteAsync(id, User.GetUserId());
        return NoContent();
    }
}
