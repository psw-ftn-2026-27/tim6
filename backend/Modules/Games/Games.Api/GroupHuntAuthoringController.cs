using Games.Application.GroupHuntAuthoring;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Games.Api;

[ApiController]
[Route("api/games/group-hunts")]
[Authorize(Roles = "administrator")]
public sealed class GroupHuntAuthoringController : ControllerBase
{
    private readonly GroupHuntAuthoringService _authoringService;
    private readonly GroupHuntAuthoringQueries _authoringQueries;

    public GroupHuntAuthoringController(
        GroupHuntAuthoringService authoringService,
        GroupHuntAuthoringQueries authoringQueries)
    {
        _authoringService = authoringService;
        _authoringQueries = authoringQueries;
    }

    [HttpGet]
    public async Task<ActionResult<List<GroupHuntSummaryDto>>> GetAll()
    {
        return await _authoringQueries.GetAllAsync();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupHuntDto>> Get(Guid id)
    {
        return await _authoringQueries.GetAsync(id);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(GroupHuntDetailsDto dto)
    {
        return await _authoringService.CreateAsync(dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> EditDetails(Guid id, GroupHuntDetailsDto dto)
    {
        await _authoringService.EditDetailsAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _authoringService.DeleteAsync(id);
        return NoContent();
    }
}
