using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Application.JobRunning;

namespace Shared.Api;

[ApiController]
[Route("api/shared/jobs")]
[Authorize(Roles = "administrator")]
public sealed class JobRunningController : ControllerBase
{
    private readonly JobRunningService _service;

    public JobRunningController(JobRunningService service)
    {
        _service = service;
    }

    [HttpPost("{id:guid}/retry")]
    public async Task<ActionResult> Retry(Guid id)
    {
        await _service.RetryAsync(id);
        return NoContent();
    }
}
