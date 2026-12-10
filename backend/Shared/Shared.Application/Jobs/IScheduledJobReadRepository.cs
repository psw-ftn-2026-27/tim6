using Shared.Application.JobReading;
using Shared.Domain;
using Shared.Domain.Jobs;

namespace Shared.Application.Jobs;

public interface IScheduledJobReadRepository
{
    Task<List<Guid>> GetDueJobIdsAsync(DateTime now);
    Task<PageResult<ScheduledJobDto>> GetPageAsync(ScheduledJobStatus status, DateTime succeededSince,
        int page, int pageSize);
}
