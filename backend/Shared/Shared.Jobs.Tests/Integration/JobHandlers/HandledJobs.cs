namespace Shared.Jobs.Tests.Integration.JobHandlers;

/// <summary>
/// Records what the test handlers received. Registered as scoped, so a test that resolves it
/// from the same scope as the job running service sees only the calls made in that scope.
/// </summary>
public sealed class HandledJobs
{
    private readonly List<HandledJob> _jobs = [];

    public IReadOnlyList<HandledJob> All => _jobs;

    public void Add(Guid? entityId, DateTime scheduledFor)
    {
        _jobs.Add(new HandledJob(entityId, scheduledFor));
    }
}

public sealed record HandledJob(Guid? EntityId, DateTime ScheduledFor);
