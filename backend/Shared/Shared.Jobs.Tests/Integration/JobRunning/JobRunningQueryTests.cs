using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.JobRunning;
using Shared.Jobs.Tests.Integration.Seeds;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobRunning;

public class JobRunningQueryTests : BaseIntegrationTest
{
    public JobRunningQueryTests(SharedJobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Due_jobs_are_only_scheduled_jobs_whose_time_has_passed()
    {
        using var scope = Factory.Services.CreateScope();
        var queries = scope.ServiceProvider.GetRequiredService<JobRunningQueries>();

        var dueJobIds = await queries.GetDueJobIdsAsync();

        dueJobIds.Should().Contain([
            ScheduledJobSeed.DueJob.Id,
            ScheduledJobSeed.DueFailingJob.Id,
            ScheduledJobSeed.DuePeriodicJob.Id
        ]);
        dueJobIds.Should().NotContain([
            ScheduledJobSeed.FutureJob.Id,
            ScheduledJobSeed.SucceededJob.Id,
            ScheduledJobSeed.FailedJob.Id
        ]);
    }
}
