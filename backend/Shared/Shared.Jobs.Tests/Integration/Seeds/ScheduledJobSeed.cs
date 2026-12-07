using Shared.Domain.Jobs;
using Shared.Jobs.Tests.Integration.JobHandlers;

namespace Shared.Jobs.Tests.Integration.Seeds;

public static class ScheduledJobSeed
{
    public static readonly Guid FirstDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid SecondDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public static readonly Guid ThirdDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000003");
    public static readonly Guid FourthDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000004");
    public static readonly Guid FifthDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000005");
    public static readonly Guid SixthDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000006");
    public static readonly Guid SeventhDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000007");
    public static readonly Guid EighthDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000008");
    public static readonly Guid NinthDiscountId = Guid.Parse("20000000-0000-0000-0000-000000000009");
    public static readonly ScheduledJob DueJob;
    public static readonly ScheduledJob FutureJob;
    public static readonly ScheduledJob DueFailingJob;
    public static readonly ScheduledJob SucceededJob;
    public static readonly ScheduledJob FailedJob;
    public static readonly ScheduledJob DuePeriodicJob;
    public static readonly ScheduledJob FailedPeriodicJob;
    public static readonly ScheduledJob SucceededJobScheduledFortyDaysAgo;
    public static readonly ScheduledJob SucceededJobScheduledYesterday;
    public static readonly ScheduledJob DueUnhandledJob;
    public static readonly ScheduledJob FailedJobScheduledAgain;
    public static readonly ScheduledJob JobScheduledAgainAfterFailure;

    static ScheduledJobSeed()
    {
        DueJob = new ScheduledJob(RecordingJobHandler.Name, FirstDiscountId,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        FutureJob = new ScheduledJob(RecordingJobHandler.Name, SecondDiscountId,
            new DateTime(2099, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        DueFailingJob = new ScheduledJob(FailingJobHandler.Name, ThirdDiscountId,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        SucceededJob = new ScheduledJob(RecordingJobHandler.Name, FourthDiscountId,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        SucceededJob.RecordSuccess();
        FailedJob = new ScheduledJob(RecordingJobHandler.Name, FifthDiscountId,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        FailedJob.RecordFailure("First error");
        FailedJob.RecordFailure("Second error");
        FailedJob.RecordFailure("Third error");
        FailedJob.RecordFailure("Fourth error");
        DuePeriodicJob = new ScheduledJob(PeriodicJobHandler.Name,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc), TimeSpan.FromHours(1));
        FailedPeriodicJob = new ScheduledJob(PeriodicJobHandler.Name,
            new DateTime(2025, 12, 31, 8, 0, 0, DateTimeKind.Utc), TimeSpan.FromHours(1));
        FailedPeriodicJob.RecordFailure("First periodic error");
        FailedPeriodicJob.RecordFailure("Second periodic error");
        FailedPeriodicJob.RecordFailure("Third periodic error");
        FailedPeriodicJob.RecordFailure("Fourth periodic error");
        SucceededJobScheduledFortyDaysAgo = new ScheduledJob(RecordingJobHandler.Name, EighthDiscountId,
            DateTime.UtcNow.AddDays(-40));
        SucceededJobScheduledFortyDaysAgo.RecordSuccess();
        SucceededJobScheduledYesterday = new ScheduledJob(RecordingJobHandler.Name, SeventhDiscountId,
            DateTime.UtcNow.AddDays(-1));
        SucceededJobScheduledYesterday.RecordSuccess();
        DueUnhandledJob = new ScheduledJob("test.unhandled-job", SixthDiscountId,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        FailedJobScheduledAgain = new ScheduledJob(RecordingJobHandler.Name, NinthDiscountId,
            new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));
        FailedJobScheduledAgain.RecordFailure("First error");
        FailedJobScheduledAgain.RecordFailure("Second error");
        FailedJobScheduledAgain.RecordFailure("Third error");
        FailedJobScheduledAgain.RecordFailure("Fourth error");
        JobScheduledAgainAfterFailure = new ScheduledJob(RecordingJobHandler.Name, NinthDiscountId,
            new DateTime(2099, 1, 1, 8, 0, 0, DateTimeKind.Utc));
    }
}
