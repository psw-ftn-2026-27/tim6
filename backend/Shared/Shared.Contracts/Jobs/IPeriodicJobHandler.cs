namespace Shared.Contracts.Jobs;

public interface IPeriodicJobHandler : IJobHandler
{
    TimeSpan Interval { get; }
}
