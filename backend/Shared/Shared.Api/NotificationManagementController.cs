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

    public NotificationManagementController(NotificationManagementService service) => _service = service;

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
