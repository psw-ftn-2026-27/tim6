using System.Net;
using System.Net.Http.Json;
using Exploration.Application.TourExecutionBrowsing;
using Exploration.Application.Tours;
using Exploration.Domain.TourExecutions;
using Exploration.Tests.Integration.Seeds;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Exploration.Tests.Integration.TourExecutionBrowsing;

public class TourExecutionBrowsingQueryTests : BaseIntegrationTest
{
    public TourExecutionBrowsingQueryTests(ExplorationApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_with_several_sessions_of_a_tour_gets_the_latest_one_even_when_it_is_abandoned()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ExplorerWhoAbandonedATourAfterCompletingIt, "explorer");

        var latestId = await client.GetFromJsonAsync<Guid?>($"/api/exploration/tour-executions/latest/{TourSeed.PublishedMonasteries.Id}", JsonOptions);

        latestId.Should().Be(TourExecutionSeed.ReturningExplorersLaterAbandonedMonasteries.Id);
    }

    [Fact]
    public async Task Tourist_without_a_session_of_a_tour_gets_nothing_while_other_tourists_have_theirs()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/tour-executions/latest/{TourSeed.PublishedMonasteries.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Anonymous_user_cannot_get_the_latest_session()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tour-executions/latest/{TourSeed.PublishedMonasteries.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_get_the_latest_session()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tour-executions/latest/{TourSeed.PublishedMonasteries.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Tourist_sees_their_session_with_the_path_the_distance_and_the_key_points_with_arrival_times()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ThirdExplorer, "explorer");
        var execution = TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints;
        var keyPoints = TourSeed.PublishedFortressUndergroundWithPreview.KeyPoints.OrderBy(keyPoint => keyPoint.Order).ToList();
        var path = RecordedPositionSeed.All
            .Where(position => position.ExecutionId == execution.Id)
            .OrderBy(position => position.RecordedAt)
            .Select(position => position.Location)
            .ToList();
        var expectedDistance = path[0].DistanceTo(path[1]) + path[1].DistanceTo(path[2]);

        var details = await client.GetFromJsonAsync<TourExecutionDetailsDto>($"/api/exploration/tour-executions/{execution.Id}", JsonOptions);

        details!.Status.Should().Be(TourExecutionStatus.Active);
        details.StartedAt.Should().BeCloseTo(execution.StartedAt, TimeSpan.FromMilliseconds(1));
        details.PathSegments.Should().ContainSingle().Which.Should().Equal(path.Select(location => new LocationDto(location.Latitude, location.Longitude)));
        details.DistanceInMeters.Should().BeApproximately(expectedDistance, 0.001);
        details.KeyPoints.Select(keyPoint => keyPoint.Name).Should().Equal(keyPoints.Select(keyPoint => keyPoint.Name));
        details.KeyPoints.Select(keyPoint => keyPoint.Location).Should().Equal(
            keyPoints.Select(keyPoint => new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude)));
        details.KeyPoints.Select(keyPoint => keyPoint.Status).Should().Equal(
            KeyPointStatus.Reached, KeyPointStatus.Reached, KeyPointStatus.Remaining);
        details.KeyPoints[0].ReachedAt.Should().BeCloseTo(execution.CompletedKeyPoints[0].ReachedAt, TimeSpan.FromMilliseconds(1));
        details.KeyPoints[1].ReachedAt.Should().BeCloseTo(execution.CompletedKeyPoints[1].ReachedAt, TimeSpan.FromMilliseconds(1));
        details.KeyPoints[2].ReachedAt.Should().BeNull();
    }

    [Fact]
    public async Task Tourist_sees_the_path_of_a_resumed_session_split_where_it_was_abandoned()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ExplorerWhoResumedATour, "explorer");
        var first = RecordedPositionSeed.ResumedFortressUndergroundStart.Location;
        var second = RecordedPositionSeed.ResumedFortressUndergroundBeforeAbandoning.Location;
        var third = RecordedPositionSeed.ResumedFortressUndergroundAtTheResumption.Location;
        var fourth = RecordedPositionSeed.ResumedFortressUndergroundAfterTheResumption.Location;

        var details = await client.GetFromJsonAsync<TourExecutionDetailsDto>($"/api/exploration/tour-executions/{TourExecutionSeed.ResumedFortressUnderground.Id}", JsonOptions);

        details!.PathSegments.Should().HaveCount(2);
        details.PathSegments[0].Should().Equal(new LocationDto(first.Latitude, first.Longitude), new LocationDto(second.Latitude, second.Longitude));
        details.PathSegments[1].Should().Equal(new LocationDto(third.Latitude, third.Longitude), new LocationDto(fourth.Latitude, fourth.Longitude));
        details.DistanceInMeters.Should().BeApproximately(first.DistanceTo(second) + third.DistanceTo(fourth), 0.001);
    }

    [Fact]
    public async Task Tourist_sees_unreached_key_points_as_missed_in_a_recently_abandoned_session_after_starting_the_tour_over()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ExplorerWhoStartedATourOver, "explorer");
        var execution = TourExecutionSeed.StartedOverExplorersAbandonedFortressUndergroundAfterTheFirstKeyPoint;

        var details = await client.GetFromJsonAsync<TourExecutionDetailsDto>($"/api/exploration/tour-executions/{execution.Id}", JsonOptions);

        details!.KeyPoints.Select(keyPoint => keyPoint.Status).Should().Equal(
            KeyPointStatus.Reached, KeyPointStatus.Missed, KeyPointStatus.Missed);
    }

    [Fact]
    public async Task Tourist_gets_only_their_own_sessions_from_the_newest_with_the_tour_and_the_progress()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ExplorerWithAnExecutionOfEachStatus, "explorer");
        var active = TourExecutionSeed.OverviewExplorersActivePalic;
        var abandoned = TourExecutionSeed.OverviewExplorersAbandonedForestTrailAfterTheFirstKeyPoint;
        var completed = TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours;

        var executions = await client.GetFromJsonAsync<PageResult<MyExecutionDto>>("/api/exploration/tour-executions/mine", JsonOptions);

        executions!.Items.Select(execution => execution.Id).Should().Equal(active.Id, abandoned.Id, completed.Id);
        executions.Items.Select(execution => execution.TourName).Should().Equal(
            TourSeed.PublishedPalicWithoutPreview.Name, TourSeed.PublishedForestTrailWithUntrimmedTag.Name, TourSeed.PublishedMonasteries.Name);
        executions.Items.Select(execution => execution.Status).Should().Equal(
            TourExecutionStatus.Active, TourExecutionStatus.Abandoned, TourExecutionStatus.Completed);
        executions.Items.Select(execution => execution.CompletionPercentage).Should().Equal(0, 50, 100);
        executions.Items[2].StartedAt.Should().BeCloseTo(completed.StartedAt, TimeSpan.FromMilliseconds(1));
        executions.Items[2].DurationInSeconds.Should().BeApproximately(completed.GetDuration(DateTime.UtcNow).TotalSeconds, 1);
    }

    [Fact]
    public async Task Second_page_continues_with_older_sessions_and_the_total_covers_all_of_the_tourists_sessions()
    {
        var touristId = TourExecutionSeed.ExplorerWithAnExecutionOfEachStatus;
        var client = Factory.CreateClientFor(touristId, "explorer");

        var executions = await client.GetFromJsonAsync<PageResult<MyExecutionDto>>("/api/exploration/tour-executions/mine?page=2&pageSize=2", JsonOptions);

        executions!.Items.Select(execution => execution.Id).Should().Equal(TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours.Id);
        executions.TotalCount.Should().Be(TourExecutionSeed.All.Count(execution => execution.TouristId == touristId));
    }

    [Fact]
    public async Task Tourist_gets_statistics_of_their_own_sessions_unaffected_by_other_tourists()
    {
        var client = Factory.CreateClientFor(TourExecutionSeed.ExplorerWithAnExecutionOfEachStatus, "explorer");
        var completed = TourExecutionSeed.OverviewExplorersMonasteriesCompletedInTwoHours;
        var expectedMeters =
            RecordedPositionSeed.OverviewExplorersMonasteriesStart.Location.DistanceTo(RecordedPositionSeed.OverviewExplorersMonasteriesEnd.Location)
            + RecordedPositionSeed.OverviewExplorersForestTrailStart.Location.DistanceTo(RecordedPositionSeed.OverviewExplorersForestTrailBeforeAbandoning.Location);

        var statistics = await client.GetFromJsonAsync<ExecutionStatisticsDto>("/api/exploration/tour-executions/mine/statistics", JsonOptions);

        statistics!.CompletedTourCount.Should().Be(1);
        statistics.AbandonedTourCount.Should().Be(1);
        statistics.CompletionPercentage.Should().Be(50);
        statistics.TotalKilometers.Should().BeApproximately(expectedMeters / 1000, 0.001);
        statistics.AverageCompletedDurationInSeconds.Should().BeApproximately(completed.GetDuration(DateTime.UtcNow).TotalSeconds, 1);
        statistics.FavoriteTags.Should().Equal(TourSeed.PublishedMonasteries.Tags);
    }

    [Theory]
    [InlineData("mine")]
    [InlineData("mine/statistics")]
    public async Task Anonymous_user_cannot_see_the_overview_of_own_sessions(string overview)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tour-executions/{overview}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("mine")]
    [InlineData("mine/statistics")]
    public async Task Administrator_cannot_see_the_overview_of_own_sessions(string overview)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tour-executions/{overview}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Tourist_does_not_see_another_tourists_session()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/exploration/tour-executions/{TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_a_session()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/exploration/tour-executions/{TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_a_session()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/exploration/tour-executions/{TourExecutionSeed.ThirdExplorersActiveFortressUndergroundAfterTwoKeyPoints.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
