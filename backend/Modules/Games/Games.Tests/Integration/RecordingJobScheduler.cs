using Shared.Contracts.Jobs;

namespace Games.Tests.Integration;

// Stands in for the scheduler of Shared, because the jobs it stores live on the shared schema,
// which the module's tests cannot read. It only remembers the calls, so a test can check that a
// plan's deadline job was scheduled or cancelled. The test base class clears it before every test.
public sealed class RecordingJobScheduler : IJobScheduler
{
    private readonly List<RecordedJob> _scheduled = [];
    private readonly List<RecordedJob> _cancelled = [];

    public IReadOnlyList<RecordedJob> Scheduled => _scheduled;
    public IReadOnlyList<RecordedJob> Cancelled => _cancelled;

    public Task ScheduleAsync(string jobName, Guid entityId, DateTime scheduledFor)
    {
        _scheduled.Add(new RecordedJob(jobName, entityId, scheduledFor));
        return Task.CompletedTask;
    }

    public Task CancelAsync(string jobName, Guid entityId)
    {
        _cancelled.Add(new RecordedJob(jobName, entityId, null));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        _scheduled.Clear();
        _cancelled.Clear();
    }
}

// The time is missing for a cancelled job, which is named only by its job name and entity.
public sealed record RecordedJob(string JobName, Guid EntityId, DateTime? ScheduledFor);
