using Shared.Contracts.Jobs;

namespace Shared.Jobs.Tests.Integration.JobHandlers;

public sealed class UnscheduledPeriodicJobHandler : IPeriodicJobHandler
{
    public const string Name = "test.unscheduled-periodic-job";

    public string JobName => Name;

    public TimeSpan Interval => TimeSpan.FromDays(1);

    public Task HandleAsync(Guid? entityId, DateTime scheduledFor)
    {
        return Task.CompletedTask;
    }
}
