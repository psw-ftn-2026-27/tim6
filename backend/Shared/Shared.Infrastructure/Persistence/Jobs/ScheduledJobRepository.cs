using Microsoft.EntityFrameworkCore;
using Shared.Application.Jobs;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Persistence.Jobs;

internal sealed class ScheduledJobRepository : IScheduledJobRepository
{
    private readonly SharedDbContext _dbContext;

    public ScheduledJobRepository(SharedDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ScheduledJob?> GetAsync(Guid id)
    {
        return _dbContext.ScheduledJobs.FirstOrDefaultAsync(job => job.Id == id);
    }

    public Task<ScheduledJob?> GetScheduledAsync(string jobName, Guid? entityId)
    {
        return _dbContext.ScheduledJobs.FirstOrDefaultAsync(job =>
            job.JobName == jobName && job.EntityId == entityId && job.Status == ScheduledJobStatus.Scheduled);
    }

    public void Add(ScheduledJob job)
    {
        _dbContext.ScheduledJobs.Add(job);
    }

    public void Remove(ScheduledJob job)
    {
        _dbContext.ScheduledJobs.Remove(job);
    }
}
