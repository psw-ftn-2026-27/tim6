using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Games.Domain.LocationChallenges;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.LocationChallengeSolving;

public class LocationChallengeSolvingCommandTests : BaseIntegrationTest
{
    public LocationChallengeSolvingCommandTests(GamesApiFactory factory) : base(factory) { }

    private static LocationDto AtStartOf(LocationChallenge challenge) =>
        new(challenge.Location!.Latitude, challenge.Location.Longitude);

    private static readonly LocationDto FarAway = new(45.2700, 19.8300);

    [Fact]
    public async Task Explorer_near_the_start_location_activates_a_challenge_and_gets_an_attempt_with_a_radius_in_the_allowed_range()
    {
        var challenge = LocationChallengeSeed.PublishedRiversideDetails;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.LocationChallengeAttempts.Count();
        var farthestPointDistance = challenge.HiddenPoints.Max(point => challenge.Location!.DistanceTo(point.Location));

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/activate", AtStartOf(challenge));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var attemptId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.LocationChallengeAttempts.Count().Should().Be(attemptCountBefore + 1);
        var stored = assertContext.LocationChallengeAttempts.Single(attempt => attempt.Id == attemptId);
        stored.LocationChallengeId.Should().Be(challenge.Id);
        stored.ExplorerId.Should().Be(WellKnownUsers.Explorer);
        stored.RadiusInMeters.Should().BeInRange(farthestPointDistance, farthestPointDistance + 100);
        stored.CompletedAt.Should().BeNull();
        stored.RevealedHiddenPointIds.Should().BeEmpty();
    }

    [Fact]
    public async Task Activating_an_open_attempt_again_continues_it_and_the_explorer_still_has_one_attempt_for_the_challenge()
    {
        var openAttempt = LocationChallengeAttemptSeed.ExplorersOpenBridgeViewsWithFirstPointRevealed;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{openAttempt.LocationChallengeId}/activate", FarAway);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var attemptId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        attemptId.Should().Be(openAttempt.Id);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.LocationChallengeAttempts.Single(attempt =>
            attempt.LocationChallengeId == openAttempt.LocationChallengeId && attempt.ExplorerId == WellKnownUsers.Explorer);
        stored.Id.Should().Be(openAttempt.Id);
        stored.RadiusInMeters.Should().Be(openAttempt.RadiusInMeters);
        stored.RevealedHiddenPointIds.Should().Equal(openAttempt.RevealedHiddenPointIds);
    }

    [Fact]
    public async Task Activation_too_far_from_the_start_location_stores_no_attempt()
    {
        var challenge = LocationChallengeSeed.PublishedRiversideDetails;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.LocationChallengeAttempts.Count();

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/activate", FarAway);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.LocationChallengeAttempts.Count().Should().Be(attemptCountBefore);
        assertContext.LocationChallengeAttempts.Any(attempt => attempt.LocationChallengeId == challenge.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Unknown_location_challenge_cannot_be_activated()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.LocationChallengeAttempts.Count();

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{Guid.NewGuid()}/activate", FarAway);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.LocationChallengeAttempts.Count().Should().Be(attemptCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_activate_a_location_challenge()
    {
        var challenge = LocationChallengeSeed.PublishedRiversideDetails;
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/activate", AtStartOf(challenge));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_activate_a_location_challenge()
    {
        var challenge = LocationChallengeSeed.PublishedRiversideDetails;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/activate", AtStartOf(challenge));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Check_at_the_last_unrevealed_hidden_point_stores_it_and_completes_the_attempt()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var lastPoint = challenge.HiddenPoints[1];
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var position = new LocationDto(lastPoint.Location.Latitude, lastPoint.Location.Longitude);

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.LocationChallengeAttempts.Single(attempt =>
            attempt.Id == LocationChallengeAttemptSeed.ExplorersOpenBridgeViewsWithFirstPointRevealed.Id);
        stored.RevealedHiddenPointIds.Should().BeEquivalentTo(challenge.HiddenPoints.Select(point => point.Id));
        stored.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Completing_a_location_challenge_records_the_explorers_progress_as_solved_with_the_challenge_xp()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var lastPoint = challenge.HiddenPoints[1];
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var position = new LocationDto(lastPoint.Location.Latitude, lastPoint.Location.Longitude);

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var progress = assertContext.ChallengeProgresses.Single(stored =>
            stored.ChallengeId == challenge.Id && stored.TouristId == WellKnownUsers.Explorer);
        progress.EarnedXp.Should().Be(challenge.Xp);
        progress.IsSolved().Should().BeTrue();
    }

    [Fact]
    public async Task Explorer_without_a_recorded_total_xp_who_completes_a_location_challenge_gets_one_of_the_xp_earned_before_plus_the_award_recorded_in_the_progress()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var lastPoint = challenge.HiddenPoints[1];
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var position = new LocationDto(lastPoint.Location.Latitude, lastPoint.Location.Longitude);
        var earnedBefore = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer)
            .Sum(progress => progress.EarnedXp);

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var experience = assertContext.ExplorerExperiences.Single(stored => stored.TouristId == WellKnownUsers.Explorer);
        experience.TotalXp.Should().Be(earnedBefore + challenge.Xp);
        var progress = assertContext.ChallengeProgresses.Single(stored =>
            stored.ChallengeId == challenge.Id && stored.TouristId == WellKnownUsers.Explorer);
        progress.LastXpAward.Should().Be(new XpAward(challenge.Xp, earnedBefore, earnedBefore + challenge.Xp));
    }

    [Fact]
    public async Task Explorer_with_a_recorded_total_xp_who_completes_a_location_challenge_gets_exactly_the_award_added_to_it_and_no_second_total_is_stored()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var lastPoint = challenge.HiddenPoints[1];
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");
        var position = new LocationDto(lastPoint.Location.Latitude, lastPoint.Location.Longitude);
        var totalBefore = ExplorerExperienceSeed.ExperienceOfExplorerWithRecordedTotalXp.TotalXp;

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var experience = assertContext.ExplorerExperiences
            .Where(stored => stored.TouristId == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .Should().ContainSingle().Subject;
        experience.TotalXp.Should().Be(totalBefore + challenge.Xp);
        assertContext.ChallengeProgresses
            .Single(stored => stored.ChallengeId == challenge.Id
                && stored.TouristId == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .LastXpAward.Should().Be(new XpAward(challenge.Xp, totalBefore, totalBefore + challenge.Xp));
    }

    [Fact]
    public async Task Check_far_from_every_hidden_point_leaves_the_attempt_unchanged()
    {
        var openAttempt = LocationChallengeAttemptSeed.ExplorersOpenBridgeViewsWithFirstPointRevealed;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{openAttempt.LocationChallengeId}/check-location", FarAway);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.LocationChallengeAttempts.Single(attempt => attempt.Id == openAttempt.Id);
        stored.RevealedHiddenPointIds.Should().Equal(openAttempt.RevealedHiddenPointIds);
        stored.CompletedAt.Should().BeNull();
        assertContext.ChallengeProgresses.Any(progress => progress.ChallengeId == openAttempt.LocationChallengeId).Should().BeFalse();
    }

    [Fact]
    public async Task Check_without_an_open_attempt_is_rejected()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var firstPoint = challenge.HiddenPoints[0];
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var position = new LocationDto(firstPoint.Location.Latitude, firstPoint.Location.Longitude);

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.LocationChallengeAttempts.Any(attempt => attempt.ExplorerId == WellKnownUsers.SecondExplorer).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_check_a_location()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", FarAway);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_check_a_location()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", FarAway);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Completing_the_last_location_challenge_left_in_a_plan_before_its_deadline_ends_the_plan_as_succeeded_with_the_bonus()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var lastPoint = challenge.HiddenPoints[1];
        var client = Factory.CreateClientFor(GamePlanSeed.ExplorerOneLocationChallengeFromFinishingAPlan, "explorer");
        var position = new LocationDto(lastPoint.Location.Latitude, lastPoint.Location.Longitude);

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var plan = assertContext.GamePlans.Single(stored => stored.Id == GamePlanSeed.ActivePlanOneLocationChallengeFromFinishing.Id);
        plan.Status.Should().Be(GamePlanStatus.Succeeded);
        plan.BonusAward!.Amount.Should().Be(PlanSettler.BonusXp);
        plan.CompletedByChallengeId.Should().Be(challenge.Id);
    }

    [Fact]
    public async Task Completing_a_location_challenge_that_also_completes_a_plan_stores_the_coins_of_both_on_one_account()
    {
        var explorerId = GamePlanSeed.ExplorerOneLocationChallengeFromFinishingAPlan;
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var lastPoint = challenge.HiddenPoints[1];
        var client = Factory.CreateClientFor(explorerId, "explorer");
        var position = new LocationDto(lastPoint.Location.Latitude, lastPoint.Location.Longitude);

        var response = await client.PostAsJsonAsync($"/api/games/location-challenges/{challenge.Id}/check-location", position);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var account = assertContext.CoinAccounts.Where(stored => stored.TouristId == explorerId)
            .Should().ContainSingle().Subject;
        account.Changes.Select(change => (change.Amount, change.Reason)).Should().BeEquivalentTo(new[]
        {
            (challenge.Xp, new CoinReason(CoinReasonKind.Challenge, challenge.Name)),
            (PlanSettler.BonusXp, new CoinReason(CoinReasonKind.Plan, null))
        });
    }
}
