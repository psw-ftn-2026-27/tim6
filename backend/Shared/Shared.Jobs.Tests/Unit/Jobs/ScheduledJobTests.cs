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

    [Fact]
    public void A_scheduled_job_cannot_be_retried()
    {
        var job = NewJob();

        var act = () => job.Retry(false);

        act.Should().Throw<DomainException>();
        job.Status.Should().Be(ScheduledJobStatus.Scheduled);
    }

    [Fact]
    public void A_succeeded_job_cannot_be_retried()
    {
        var job = NewJob();
        job.RecordSuccess();

        var act = () => job.Retry(false);

        act.Should().Throw<DomainException>();
        job.Status.Should().Be(ScheduledJobStatus.Succeeded);
    }

    [Fact]
    public void A_failed_periodic_job_cannot_be_retried()
    {
        var job = new ScheduledJob("shared.cleanup", new DateTime(2027, 4, 1, 10, 0, 0, DateTimeKind.Utc), TimeSpan.FromHours(1));
        FailFourTimes(job);

        var act = () => job.Retry(false);

        act.Should().Throw<DomainException>();
        job.Status.Should().Be(ScheduledJobStatus.Failed);
    }

    [Fact]
    public void A_failed_job_cannot_be_retried_while_the_same_job_is_scheduled_again()
    {
        var job = NewJob();
        FailFourTimes(job);

        var act = () => job.Retry(true);

        act.Should().Throw<DomainException>();
        job.Status.Should().Be(ScheduledJobStatus.Failed);
    }

    [Fact]
    public void A_retried_job_that_fails_again_is_failed_with_every_error()
    {
        var job = NewJob();
        FailFourTimes(job);
        job.Retry(false);

        job.RecordFailure("Error 5");

        job.Status.Should().Be(ScheduledJobStatus.Failed);
        job.Attempts.Select(attempt => attempt.Error).Should()
            .Equal("Error 1", "Error 2", "Error 3", "Error 4", "Error 5");
    }

    [Fact]
    public void A_periodic_job_gets_its_next_execution_one_period_later()
    {
        var scheduledFor = DateTime.UtcNow.AddMinutes(-10);
        var job = new ScheduledJob("shared.cleanup", scheduledFor, TimeSpan.FromHours(1));
        job.RecordSuccess();

        var next = job.NextExecution();

        next!.ScheduledFor.Should().Be(scheduledFor.AddHours(1));
        next.Interval.Should().Be(TimeSpan.FromHours(1));
        next.Status.Should().Be(ScheduledJobStatus.Scheduled);
    }

    [Fact]
    public void A_periodic_job_skips_the_periods_it_missed()
    {
        var scheduledFor = DateTime.UtcNow.AddDays(-3).AddHours(-1);
        var job = new ScheduledJob("shared.cleanup", scheduledFor, TimeSpan.FromDays(1));
        job.RecordSuccess();

        var next = job.NextExecution();

        next!.ScheduledFor.Should().Be(scheduledFor.AddDays(4));
    }

    [Fact]
    public void A_periodic_job_that_failed_four_times_still_gets_its_next_execution()
    {
        var scheduledFor = DateTime.UtcNow.AddMinutes(-10);
        var job = new ScheduledJob("shared.cleanup", scheduledFor, TimeSpan.FromHours(1));
        FailFourTimes(job);

        var next = job.NextExecution();

        next!.ScheduledFor.Should().Be(scheduledFor.AddHours(1));
        next.Status.Should().Be(ScheduledJobStatus.Scheduled);
    }

    private static ScheduledJob NewJob() =>
        new("payment.discount-start", Guid.NewGuid(), new DateTime(2027, 4, 1, 10, 0, 0, DateTimeKind.Utc));

    private static void FailFourTimes(ScheduledJob job)
    {
        for (var attempt = 1; attempt <= 4; attempt++)
        {
            job.RecordFailure($"Error {attempt}");
        }
    }
}
