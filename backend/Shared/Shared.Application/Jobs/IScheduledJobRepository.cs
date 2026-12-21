using Shared.Domain.Jobs;

namespace Shared.Application.Jobs;

public interface IScheduledJobRepository
{
    Task<ScheduledJob?> GetAsync(Guid id);
    Task<ScheduledJob?> GetScheduledAsync(string jobName, Guid? entityId);
    void Add(ScheduledJob job);
    void Remove(ScheduledJob job);
}
