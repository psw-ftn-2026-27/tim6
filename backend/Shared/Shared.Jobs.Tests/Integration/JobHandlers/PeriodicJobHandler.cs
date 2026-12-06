using Shared.Contracts.Jobs;

namespace Shared.Jobs.Tests.Integration.JobHandlers;

public sealed class PeriodicJobHandler : IPeriodicJobHandler
{
    public const string Name = "test.periodic-job";

    public string JobName => Name;

    public TimeSpan Interval => TimeSpan.FromHours(1);

    public Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        return Task.CompletedTask;
    }
}
