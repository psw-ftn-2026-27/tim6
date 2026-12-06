namespace Shared.Application.Jobs;

public interface IScheduledJobReadRepository
{
    Task<List<Guid>> GetDueJobIdsAsync(DateTime now);
}
