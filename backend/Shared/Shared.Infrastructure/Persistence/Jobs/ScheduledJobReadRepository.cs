using Microsoft.EntityFrameworkCore;
using Shared.Application.JobReading;
using Shared.Application.Jobs;
using Shared.Domain;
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

    public async Task<PageResult<ScheduledJobDto>> GetPageAsync(ScheduledJobStatus status, DateTime succeededSince,
        int page, int pageSize)
    {
        var jobs = _dbContext.ScheduledJobs.AsNoTracking()
            .Where(job => job.Status == status)
            .Where(job => job.Status != ScheduledJobStatus.Succeeded
                || job.Attempts.Any(attempt => attempt.AttemptedAt >= succeededSince));
        var count = await jobs.CountAsync();
        var items = await jobs.OrderBy(job => job.ScheduledFor)
            .ThenBy(job => job.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(job => new ScheduledJobDto(job.Id, job.JobName, job.EntityId, job.ScheduledFor,
                job.Status, job.Interval != null,
                job.Attempts.Select(attempt => new JobAttemptDto(attempt.AttemptedAt, attempt.Error)).ToList()))
            .ToListAsync();
        return new PageResult<ScheduledJobDto>(items, count);
    }
}
