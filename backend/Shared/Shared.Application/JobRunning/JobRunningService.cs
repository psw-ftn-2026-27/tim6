using Shared.Application.Jobs;
using Shared.Contracts.Jobs;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;

namespace Shared.Application.JobRunning;

public sealed class JobRunningService
{
    private readonly IScheduledJobRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IJobHandler> _handlers;

    public JobRunningService(IScheduledJobRepository repository, IUnitOfWork unitOfWork,
        IEnumerable<IJobHandler> handlers)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _handlers = handlers;
    }

    public async Task RunAsync(Guid jobId)
    {
        var job = await _repository.GetAsync(jobId)
            ?? throw new NotFoundException("Scheduled job doesn't exist.");
        job.EnsureCanRun();

        var error = await TryHandleAsync(job);
        if (error is null)
        {
            job.RecordSuccess();
        }
        else
        {
            job.RecordFailure(error);
        }

        var nextJob = job.NextExecution();
        if (nextJob is not null)
        {
            _repository.Add(nextJob);
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RetryAsync(Guid jobId)
    {
        var job = await _repository.GetAsync(jobId)
            ?? throw new NotFoundException("Scheduled job doesn't exist.");
        var pairHasScheduledJob = await _repository.GetScheduledAsync(job.JobName, job.EntityId) is not null;

        job.Retry(pairHasScheduledJob);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task SchedulePeriodicJobsAsync()
    {
        foreach (var handler in _handlers.OfType<IPeriodicJobHandler>())
        {
            var job = await _repository.GetScheduledAsync(handler.JobName, null);
            if (job is null)
            {
                _repository.Add(new ScheduledJob(handler.JobName, DateTime.UtcNow, handler.Interval));
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }

    // The one try/catch in an application service: a handler's exception is a recorded
    // attempt, not an error for the caller (see backend/AGENTS.md, Validation and errors).
    private async Task<string?> TryHandleAsync(ScheduledJob job)
    {
        var handler = _handlers.FirstOrDefault(handler => handler.JobName == job.JobName);
        if (handler is null)
        {
            return $"No handler is registered for the job '{job.JobName}'.";
        }

        try
        {
            await handler.HandleAsync(job.EntityId, job.ScheduledFor);
            return null;
        }
        catch (Exception exception)
        {
            return $"{exception.GetType().Name}: {exception.Message}";
        }
    }
}
