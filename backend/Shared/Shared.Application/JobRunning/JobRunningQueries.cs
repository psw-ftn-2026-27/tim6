using Shared.Application.Jobs;

namespace Shared.Application.JobRunning;

public sealed class JobRunningQueries
{
    private readonly IScheduledJobReadRepository _repository;

    public JobRunningQueries(IScheduledJobReadRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Guid>> GetDueJobIdsAsync() => _repository.GetDueJobIdsAsync(DateTime.UtcNow);
}
