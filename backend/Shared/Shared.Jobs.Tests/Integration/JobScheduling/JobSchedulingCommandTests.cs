using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Jobs;
using Shared.Domain.Jobs;
using Shared.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.JobHandlers;
using Shared.Jobs.Tests.Integration.Seeds;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobScheduling;

public class JobSchedulingCommandTests : BaseIntegrationTest
{
    public JobSchedulingCommandTests(SharedJobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task A_scheduled_job_is_stored_as_scheduled_for_its_pair()
    {
        using var scope = Factory.Services.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
        var discountId = Guid.NewGuid();
        var scheduledFor = new DateTime(2027, 3, 1, 10, 0, 0, DateTimeKind.Utc);
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.ScheduledJobs.Count();

        await scheduler.ScheduleAsync(RecordingJobHandler.Name, discountId, scheduledFor);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(countBefore + 1);
        var stored = assertContext.ScheduledJobs.Single(job => job.EntityId == discountId);
        stored.JobName.Should().Be(RecordingJobHandler.Name);
        stored.ScheduledFor.Should().Be(scheduledFor);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
    }

    [Fact]
    public async Task Scheduling_a_pair_again_moves_its_job_and_creates_no_other()
    {
        using var scope = Factory.Services.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
        var scheduledFor = new DateTime(2099, 6, 1, 10, 0, 0, DateTimeKind.Utc);
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.ScheduledJobs.Count();

        await scheduler.ScheduleAsync(RecordingJobHandler.Name, ScheduledJobSeed.SecondDiscountId, scheduledFor);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(countBefore);
        var stored = assertContext.ScheduledJobs.Single(job => job.EntityId == ScheduledJobSeed.SecondDiscountId);
        stored.Id.Should().Be(ScheduledJobSeed.FutureJob.Id);
        stored.ScheduledFor.Should().Be(scheduledFor);
        stored.Status.Should().Be(ScheduledJobStatus.Scheduled);
    }

    [Fact]
    public async Task Cancelling_removes_the_scheduled_job_of_the_pair()
    {
        using var scope = Factory.Services.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.ScheduledJobs.Count();

        await scheduler.CancelAsync(RecordingJobHandler.Name, ScheduledJobSeed.SecondDiscountId);

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(countBefore - 1);
        assertContext.ScheduledJobs.Any(job => job.Id == ScheduledJobSeed.FutureJob.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Cancelling_a_pair_without_a_scheduled_job_passes_without_error()
    {
        using var scope = Factory.Services.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.ScheduledJobs.Count();

        var act = () => scheduler.CancelAsync(RecordingJobHandler.Name, Guid.NewGuid());

        await act.Should().NotThrowAsync();
        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.ScheduledJobs.Count().Should().Be(countBefore);
    }
}
