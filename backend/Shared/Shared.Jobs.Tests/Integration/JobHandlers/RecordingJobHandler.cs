using Shared.Contracts.Jobs;

namespace Shared.Jobs.Tests.Integration.JobHandlers;

public sealed class RecordingJobHandler : IJobHandler
{
    public const string Name = "test.recording-job";

    private readonly HandledJobs _handledJobs;

    public RecordingJobHandler(HandledJobs handledJobs)
    {
        _handledJobs = handledJobs;
    }

    public string JobName => Name;

    public Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        _handledJobs.Add(entityId, scheduledFor);
        return Task.CompletedTask;
    }
}
