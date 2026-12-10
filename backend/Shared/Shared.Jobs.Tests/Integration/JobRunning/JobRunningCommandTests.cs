using System.Net;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.JobRunning;
using Shared.Domain.Exceptions;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.JobHandlers;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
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
    public async Task A_job_without_a_registered_handler_is_recorded_as_a_failed_attempt()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();

        await service.RunAsync(ScheduledJobSeed.DueUnhandledJob.Id);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.DueUnhandledJob.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.Attempts.Should().ContainSingle().Which.Error.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task A_failed_job_cannot_run_again_and_stays_unchanged()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();
        var handledJobs = scope.ServiceProvider.GetRequiredService<HandledJobs>();

        var act = () => service.RunAsync(ScheduledJobSeed.FailedJob.Id);

        await act.Should().ThrowAsync<DomainException>();
        handledJobs.All.Should().BeEmpty();
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.FailedJob.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Failed);
        stored.Attempts.Should().HaveCount(ScheduledJobSeed.FailedJob.Attempts.Count);
    }

    [Fact]
    public async Task A_succeeded_periodic_job_gets_its_next_execution_after_now()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.ScheduledJobs.Count();
        var runAt = DateTime.UtcNow;

        await service.RunAsync(ScheduledJobSeed.DuePeriodicJob.Id);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(countBefore + 1);
        assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.DuePeriodicJob.Id)
            .Status.Should().Be(ScheduledJobStatus.Succeeded);
        var next = assertContext.ScheduledJobs.Single(job =>
            job.JobName == PeriodicJobHandler.Name && job.Status == ScheduledJobStatus.Scheduled);
        next.ScheduledFor.Should().BeAfter(runAt);
        next.Interval.Should().Be(TimeSpan.FromHours(1));
    }

    [Fact]
    public async Task A_periodic_job_is_scheduled_only_for_a_periodic_handler_that_has_none()
    {
        using var scope = Factory.Services.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<JobRunningService>();

        await service.SchedulePeriodicJobsAsync();

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs
            .Where(job => job.JobName == PeriodicJobHandler.Name && job.Status == ScheduledJobStatus.Scheduled)
            .Select(job => job.Id)
            .Should().Equal(ScheduledJobSeed.DuePeriodicJob.Id);
        assertContext.ScheduledJobs
            .Where(job => job.JobName == UnscheduledPeriodicJobHandler.Name)
            .Should().ContainSingle()
            .Which.Interval.Should().Be(TimeSpan.FromDays(1));
    }

    [Fact]
    public async Task A_retried_failed_job_is_stored_as_scheduled_with_all_earlier_attempts()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/shared/jobs/{ScheduledJobSeed.FailedJob.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.FailedJob.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
        stored.ScheduledFor.Should().Be(ScheduledJobSeed.FailedJob.ScheduledFor);
        stored.Attempts.Select(attempt => attempt.Error)
            .Should().Equal(ScheduledJobSeed.FailedJob.Attempts.Select(attempt => attempt.Error));
    }

    [Fact]
    public async Task A_job_that_has_not_failed_cannot_be_retried_and_stays_unchanged()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/shared/jobs/{ScheduledJobSeed.SucceededJob.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        var stored = assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.SucceededJob.Id);
        stored.Status.Should().Be(ScheduledJobStatus.Succeeded);
        stored.Attempts.Should().HaveSameCount(ScheduledJobSeed.SucceededJob.Attempts);
    }

    [Fact]
    public async Task A_failed_job_cannot_be_retried_while_the_same_job_is_scheduled_again()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/shared/jobs/{ScheduledJobSeed.FailedJobScheduledAgain.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Single(job => job.Id == ScheduledJobSeed.FailedJobScheduledAgain.Id)
            .Status.Should().Be(ScheduledJobStatus.Failed);
        assertContext.ScheduledJobs
            .Where(job => job.EntityId == ScheduledJobSeed.NinthDiscountId && job.Status == ScheduledJobStatus.Scheduled)
            .Select(job => job.Id)
            .Should().Equal(ScheduledJobSeed.JobScheduledAgainAfterFailure.Id);
    }

    [Fact]
    public async Task A_job_that_does_not_exist_cannot_be_retried()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var scheduledCountBefore = arrangeContext.ScheduledJobs.Count(job => job.Status == ScheduledJobStatus.Scheduled);

        var response = await client.PostAsync($"/api/shared/jobs/{Guid.NewGuid()}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count(job => job.Status == ScheduledJobStatus.Scheduled)
            .Should().Be(scheduledCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_retry_a_job()
    {
        var response = await Factory.CreateClient()
            .PostAsync($"/api/shared/jobs/{ScheduledJobSeed.FailedJob.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_retry_a_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/shared/jobs/{ScheduledJobSeed.FailedJob.Id}/retry", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
