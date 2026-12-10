using Games.Application.GroupHuntStationAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/group-hunts")]
[Authorize(Roles = "administrator")]
public sealed class GroupHuntStationAuthoringController : ControllerBase
{
    private readonly GroupHuntStationAuthoringService _stationService;

    public GroupHuntStationAuthoringController(GroupHuntStationAuthoringService stationService)
    {
        _stationService = stationService;
    }

    [HttpPost("{id:guid}/stations")]
    public async Task<ActionResult<Guid>> AddStation(Guid id, StationContentDto dto)
    {
        return await _stationService.AddStationAsync(id, dto);
    }

    [HttpPut("{id:guid}/stations/{stationId:guid}")]
    public async Task<ActionResult> EditStation(Guid id, Guid stationId, StationContentDto dto)
    {
        await _stationService.EditStationAsync(id, stationId, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}/stations/{stationId:guid}")]
    public async Task<ActionResult> RemoveStation(Guid id, Guid stationId)
    {
        await _stationService.RemoveStationAsync(id, stationId);
        return NoContent();
    }

    [HttpPost("{id:guid}/stations/{stationId:guid}/move")]
    public async Task<ActionResult> MoveStation(Guid id, Guid stationId, MoveStationDto dto)
    {
        await _stationService.MoveStationAsync(id, stationId, dto);
        return NoContent();
    }
}
