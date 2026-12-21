using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Application.NotificationReading;
using Shared.Domain;

namespace Shared.Api;

[ApiController]
[Route("api/shared/notifications")]
[Authorize(Roles = "explorer, administrator")]
public sealed class NotificationReadingController : ControllerBase
{
    private readonly NotificationReadingQueries _queries;

    public NotificationReadingController(NotificationReadingQueries queries) => _queries = queries;

    [HttpGet]
    public async Task<ActionResult<PageResult<NotificationDto>>> Get([FromQuery] int page = 1,
        [FromQuery] int pageSize = 20) => await _queries.GetAsync(User.GetUserId(), page, pageSize);

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount() => await _queries.GetUnreadCountAsync(User.GetUserId());
}
