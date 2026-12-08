using Microsoft.EntityFrameworkCore;
using Shared.Application.Jobs;
using Shared.Domain.Jobs;

namespace Shared.Infrastructure.Persistence.Jobs;

internal sealed class ScheduledJobReadRepository : IScheduledJobReadRepository
{
    private readonly SharedDbContext _dbContext;

    public ScheduledJobReadRepository(SharedDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Guid>> GetDueJobIdsAsync(DateTime now)
    {
        return _dbContext.ScheduledJobs.AsNoTracking()
            .Where(job => job.Status == ScheduledJobStatus.Scheduled && job.ScheduledFor <= now)
            .OrderBy(job => job.ScheduledFor)
            .Select(job => job.Id)
            .ToListAsync();
    }
}
