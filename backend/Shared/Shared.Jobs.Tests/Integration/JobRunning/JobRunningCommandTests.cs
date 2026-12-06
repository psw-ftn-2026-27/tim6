using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.JobRunning;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.JobHandlers;
using Shared.Jobs.Tests.Integration.Seeds;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobRunning;

public class JobRunningCommandTests : BaseIntegrationTest
{
    public JobRunningCommandTests(SharedJobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task A_run_job_calls_its_handler_with_the_entity_and_the_scheduled_time_and_is_recorded_as_succeeded()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();
        var handledJobs = scope.ServiceProvider.GetRequiredService<HandledJobs>();

        await service.RunAsync(ScheduledJobSeed.DueJob.Id);

        handledJobs.All.Should().Equal(
            new HandledJob(ScheduledJobSeed.FirstDiscountId, ScheduledJobSeed.DueJob.ScheduledFor));
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.DueJob.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Succeeded);
        stored.Attempts.Should().ContainSingle().Which.Error.Should().BeNull();
    }

    [Fact]
    public async Task A_handler_error_is_recorded_and_the_job_stays_scheduled_for_a_retry()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();

        await service.RunAsync(ScheduledJobSeed.DueFailingJob.Id);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.DueFailingJob.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.ScheduledFor.Should().Be(ScheduledJobSeed.DueFailingJob.ScheduledFor);
        stored.Attempts.Should().ContainSingle().Which.Error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task A_succeeded_periodic_job_gets_its_next_execution_one_period_later()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.ScheduledJobs.Count();

        await service.RunAsync(ScheduledJobSeed.DuePeriodicJob.Id);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(countBefore + 1);
        assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.DuePeriodicJob.Id)
            .Status.Should().Be(ScheduledJobStatus.Succeeded);
        var next = assertContext.ScheduledJobs.Single(job =>
            job.JobName == PeriodicJobHandler.Name && job.Status == ScheduledJobStatus.Scheduled);
        next.ScheduledFor.Should().Be(ScheduledJobSeed.DuePeriodicJob.ScheduledFor + TimeSpan.FromHours(1));
        next.Interval.Should().Be(TimeSpan.FromHours(1));
    }
}
