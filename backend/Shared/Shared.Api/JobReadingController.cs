using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Application.JobReading;
using Shared.Domain;
using Shared.Domain.Jobs;

namespace Shared.Api;

[ApiController]
[Route("api/shared/jobs")]
[Authorize(Roles = "administrator")]
public sealed class JobReadingController : ControllerBase
{
    private readonly JobReadingQueries _queries;

    public JobReadingController(JobReadingQueries queries)
    {
        _queries = queries;
    }

    [HttpGet]
    public async Task<ActionResult<PageResult<ScheduledJobDto>>> Get(
        [FromQuery] ScheduledJobStatus status = ScheduledJobStatus.Scheduled,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        return await _queries.GetJobsAsync(status, page, pageSize);
    }
}
