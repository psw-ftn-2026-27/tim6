namespace Shared.Contracts.Jobs;

public interface IJobHandler
{
    string JobName { get; }
    Task HandleAsync(Guid? entityId, DateTime scheduledFor);
}
