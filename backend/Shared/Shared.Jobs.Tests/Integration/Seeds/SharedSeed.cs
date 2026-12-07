namespace Shared.Jobs.Tests.Integration.Seeds;

public static class SharedSeed
{
    public static readonly List<object> All =
    [
        ScheduledJobSeed.DueJob,
        ScheduledJobSeed.FutureJob,
        ScheduledJobSeed.DueFailingJob,
        ScheduledJobSeed.SucceededJob,
        ScheduledJobSeed.FailedJob,
        ScheduledJobSeed.DuePeriodicJob,
        ScheduledJobSeed.FailedPeriodicJob,
        ScheduledJobSeed.SucceededJobScheduledFortyDaysAgo,
        ScheduledJobSeed.SucceededJobScheduledYesterday,
        ScheduledJobSeed.DueUnhandledJob,
        ScheduledJobSeed.FailedJobScheduledAgain,
        ScheduledJobSeed.JobScheduledAgainAfterFailure
    ];
}
