using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Application.NotificationManagement;

namespace Shared.Api;

[ApiController]
[Route("api/shared/notifications")]
[Authorize(Roles = "explorer, administrator")]
public sealed class NotificationManagementController : ControllerBase
{
    private readonly NotificationManagementService _service;
    private readonly NotificationManagementQueries _queries;

    public NotificationManagementController(NotificationManagementService service,
        NotificationManagementQueries queries)
    {
        _service = service;
        _queries = queries;
    }

    [HttpGet("preferences")]
    public async Task<ActionResult<IReadOnlyCollection<NotificationPreferenceDto>>> GetPreferences() =>
        Ok(await _queries.GetPreferencesAsync(User.GetUserId()));

    [HttpPut("preferences/{type}")]
    public async Task<ActionResult> SetTypeEnabled(string type, SetNotificationPreferenceDto dto)
    {
        await _service.SetTypeEnabledAsync(User.GetUserId(), type, dto.Enabled);
        return NoContent();
    }

    [HttpPut("preferences/disable-all")]
    public async Task<ActionResult> DisableAll()
    {
        await _service.DisableAllAsync(User.GetUserId());
        return NoContent();
    }

    [HttpPut("{id:guid}/read")]
    public async Task<ActionResult> MarkAsRead(Guid id)
    {
        await _service.MarkAsReadAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPut("read-all")]
    public async Task<ActionResult> MarkAllAsRead()
    {
        await _service.MarkAllAsReadAsync(User.GetUserId());
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id, User.GetUserId());
        return NoContent();
    }
}
