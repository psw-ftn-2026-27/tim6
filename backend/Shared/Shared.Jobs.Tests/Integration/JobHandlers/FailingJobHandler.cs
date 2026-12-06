using Shared.Contracts.Jobs;

namespace Shared.Jobs.Tests.Integration.JobHandlers;

public sealed class FailingJobHandler : IJobHandler
{
    public const string Name = "test.failing-job";

    public string JobName => Name;

    public Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        throw new InvalidOperationException("The test handler always fails.");
    }
}
