using Shared.Domain.Exceptions;

namespace Shared.Domain.Jobs;

public sealed class ScheduledJob : AggregateRoot
{
    private const int MaxAttempts = 4;

    private readonly List<JobAttempt> _attempts = [];

    public string JobName { get; private set; }
    public Guid? EntityId { get; private set; }
    public DateTime ScheduledFor { get; private set; }
    public ScheduledJobStatus Status { get; private set; }
    public TimeSpan? Interval { get; private set; }
    public IReadOnlyList<JobAttempt> Attempts => _attempts;

    private ScheduledJob()
    {
        JobName = null!;
    }

    public ScheduledJob(string jobName, Guid entityId, DateTime scheduledFor)
        : this(jobName, scheduledFor)
    {
        EntityId = entityId;
    }

    public ScheduledJob(string jobName, DateTime scheduledFor, TimeSpan interval)
        : this(jobName, scheduledFor)
    {
        if (interval <= TimeSpan.Zero)
        {
            throw new DomainException("A periodic job requires a positive interval.");
        }

        Interval = interval;
    }

    private ScheduledJob(string jobName, DateTime scheduledFor)
        : base(Guid.NewGuid())
    {
        if (string.IsNullOrWhiteSpace(jobName))
        {
            throw new DomainException("A job requires a name.");
        }
        EnsureUtc(scheduledFor);

        JobName = jobName;
        ScheduledFor = scheduledFor;
        Status = ScheduledJobStatus.Scheduled;
    }

    public void Reschedule(DateTime scheduledFor)
    {
        EnsureScheduled();
        EnsureUtc(scheduledFor);

        ScheduledFor = scheduledFor;
    }

    public void EnsureCanRun() => EnsureScheduled();

    public void RecordSuccess()
    {
        EnsureScheduled();

        _attempts.Add(new JobAttempt(DateTime.UtcNow, null));
        Status = ScheduledJobStatus.Succeeded;
    }

    public void RecordFailure(string error)
    {
        EnsureScheduled();
        if (string.IsNullOrWhiteSpace(error))
        {
            throw new DomainException("A failed attempt requires an error.");
        }

        _attempts.Add(new JobAttempt(DateTime.UtcNow, error));
        if (_attempts.Count >= MaxAttempts)
        {
            Status = ScheduledJobStatus.Failed;
        }
    }

    public void Retry(bool pairHasScheduledJob)
    {
        if (Status != ScheduledJobStatus.Failed)
        {
            throw new DomainException("Only a failed job can be retried.");
        }
        if (Interval is not null)
        {
            throw new DomainException("A periodic job is not retried, its next execution is already scheduled.");
        }
        if (pairHasScheduledJob)
        {
            throw new DomainException("A job is not retried while the same job is scheduled again.");
        }

        Status = ScheduledJobStatus.Scheduled;
    }

    public ScheduledJob? NextExecution()
    {
        if (Interval is null || Status == ScheduledJobStatus.Scheduled)
        {
            return null;
        }

        // Missed periods are skipped: the next execution is the first period after now.
        var nextScheduledFor = ScheduledFor + Interval.Value;
        while (nextScheduledFor <= DateTime.UtcNow)
        {
            nextScheduledFor += Interval.Value;
        }

        return new ScheduledJob(JobName, nextScheduledFor, Interval.Value);
    }

    private void EnsureScheduled()
    {
        if (Status != ScheduledJobStatus.Scheduled)
        {
            throw new DomainException("Only a scheduled job can be run or rescheduled.");
        }
    }

    private static void EnsureUtc(DateTime scheduledFor)
    {
        if (scheduledFor.Kind != DateTimeKind.Utc)
        {
            throw new DomainException("A job must be scheduled in UTC.");
        }
    }
}
