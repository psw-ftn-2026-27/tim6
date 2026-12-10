using Shared.Application.Jobs;
using Shared.Domain;
using Shared.Domain.Jobs;

namespace Shared.Application.JobReading;

public sealed class JobReadingQueries
{
    private const int SucceededJobsShownForDays = 30;

    private readonly IScheduledJobReadRepository _repository;

    public JobReadingQueries(IScheduledJobReadRepository repository)
    {
        _repository = repository;
    }

    public Task<PageResult<ScheduledJobDto>> GetJobsAsync(ScheduledJobStatus status, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _repository.GetPageAsync(status, DateTime.UtcNow.AddDays(-SucceededJobsShownForDays),
            page, pageSize);
    }
}
