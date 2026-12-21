namespace Shared.Contracts.Jobs;

public interface IJobScheduler
{
    Task ScheduleAsync(string jobName, Guid entityId, DateTime scheduledFor);
    Task CancelAsync(string jobName, Guid entityId);
}
