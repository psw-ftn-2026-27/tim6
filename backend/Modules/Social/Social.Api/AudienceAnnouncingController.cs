using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Api;
using Shared.Domain;
using Social.Application.AudienceAnnouncing;

namespace Social.Api;

[ApiController]
[Route("api/social/audiences/announcements")]
[Authorize(Roles = "explorer")]
public sealed class AudienceAnnouncingController : ControllerBase
{
    private readonly AudienceAnnouncingService _announcingService;
    private readonly AudienceAnnouncingQueries _announcingQueries;

    public AudienceAnnouncingController(
        AudienceAnnouncingService announcingService,
        AudienceAnnouncingQueries announcingQueries)
    {
        _announcingService = announcingService;
        _announcingQueries = announcingQueries;
    }

    [HttpPost]
    public async Task<ActionResult<int>> Announce(AnnounceTourDto dto)
    {
        return await _announcingService.AnnounceAsync(User.GetUserId(), dto);
    }

    [HttpGet("announceable-tours")]
    public async Task<ActionResult<List<AnnounceableTourDto>>> GetAnnounceableTours()
    {
        return await _announcingQueries.GetAnnounceableToursAsync(User.GetUserId());
    }

    [HttpGet("mine")]
    public async Task<ActionResult<PageResult<MyAnnouncementDto>>> GetMyAnnouncements(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _announcingQueries.GetMyAnnouncementsAsync(User.GetUserId(), page, pageSize);
    }
}
