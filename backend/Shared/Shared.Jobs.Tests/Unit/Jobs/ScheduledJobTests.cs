using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Xunit;

namespace Shared.Jobs.Tests.Unit.Jobs;

public class ScheduledJobTests
{
    [Fact]
    public void A_succeeded_job_cannot_run_again()
    {
        var job = NewJob();
        job.RecordSuccess();

        var act = () => job.EnsureCanRun();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_succeeded_job_cannot_be_rescheduled()
    {
        var job = NewJob();
        job.RecordSuccess();

        var act = () => job.Reschedule(new DateTime(2027, 5, 1, 10, 0, 0, DateTimeKind.Utc));

        act.Should().Throw<DomainException>();
        job.ScheduledFor.Should().Be(new DateTime(2027, 4, 1, 10, 0, 0, DateTimeKind.Utc));
    }

    [Theory]
    [InlineData(3, ScheduledJobStatus.Scheduled)]
    [InlineData(4, ScheduledJobStatus.Failed)]
    public void A_job_stays_scheduled_until_its_fourth_failure_and_every_error_is_recorded(
        int failures, ScheduledJobStatus expectedStatus)
    {
        var job = NewJob();
        var errors = Enumerable.Range(1, failures).Select(attempt => $"Error {attempt}").ToList();
        foreach (var error in errors.SkipLast(1))
        {
            job.RecordFailure(error);
        }

        job.RecordFailure(errors.Last());

        job.Status.Should().Be(expectedStatus);
        job.Attempts.Select(attempt => attempt.Error).Should().Equal(errors);
    }

    private static ScheduledJob NewJob() =>
        new("payment.discount-start", Guid.NewGuid(), new DateTime(2027, 4, 1, 10, 0, 0, DateTimeKind.Utc));
}
