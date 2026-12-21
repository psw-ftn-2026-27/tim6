using Shared.Application.Jobs;
using Shared.Contracts.Jobs;
using Shared.Domain.Jobs;

namespace Shared.Application.JobScheduling;

public sealed class JobSchedulingService : IJobScheduler
{
    private readonly IScheduledJobRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public JobSchedulingService(IScheduledJobRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task ScheduleAsync(string jobName, Guid entityId, DateTime scheduledFor)
    {
        var job = await _repository.GetScheduledAsync(jobName, entityId);
        if (job is null)
        {
            _repository.Add(new ScheduledJob(jobName, entityId, scheduledFor));
        }
        else
        {
            job.Reschedule(scheduledFor);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CancelAsync(string jobName, Guid entityId)
    {
        var job = await _repository.GetScheduledAsync(jobName, entityId);
        if (job is not null)
        {
            _repository.Remove(job);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
