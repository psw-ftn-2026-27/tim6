using System.Net.Http.Json;
using FluentAssertions;
using Shared.Application.JobReading;
using Shared.Domain;
using Shared.Domain.Jobs;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration.JobReading;

public class JobReadingQueryTests : BaseIntegrationTest
{
    public JobReadingQueryTests(SharedJobsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Administrator_sees_only_jobs_in_the_chosen_state_with_the_time_and_error_of_each_attempt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var page = await client.GetFromJsonAsync<PageResult<ScheduledJobDto>>(
            "/api/shared/jobs?status=Failed&pageSize=100", JsonOptions);

        var expected = SharedSeed.All.OfType<ScheduledJob>()
            .Where(job => job.Status == ScheduledJobStatus.Failed)
            .Select(job => new ScheduledJobDto(job.Id, job.JobName, job.EntityId, job.ScheduledFor, job.Status,
                job.Interval != null,
                job.Attempts.Select(attempt => new JobAttemptDto(attempt.AttemptedAt, attempt.Error)).ToList()))
            .ToList();
        page.Should().NotBeNull();
        page.TotalCount.Should().Be(expected.Count);
        page.Items.Should().BeEquivalentTo(expected, options => options
            .Using<DateTime>(time => time.Subject.Should().BeCloseTo(time.Expectation, TimeSpan.FromMilliseconds(1)))
            .WhenTypeIs<DateTime>());
    }

    [Fact]
    public async Task A_succeeded_job_scheduled_more_than_thirty_days_ago_is_not_among_the_succeeded_jobs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var page = await client.GetFromJsonAsync<PageResult<ScheduledJobDto>>(
            "/api/shared/jobs?status=Succeeded&pageSize=100", JsonOptions);

        page.Should().NotBeNull();
        var jobIds = page.Items.Select(job => job.Id).ToList();
        jobIds.Should().Contain(ScheduledJobSeed.SucceededJobScheduledYesterday.Id);
        jobIds.Should().NotContain(ScheduledJobSeed.SucceededJobScheduledFortyDaysAgo.Id);
    }
}
