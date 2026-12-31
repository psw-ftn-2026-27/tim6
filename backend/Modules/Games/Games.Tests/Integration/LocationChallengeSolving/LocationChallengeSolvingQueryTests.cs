using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.LocationChallengeSolving;
using Games.Domain.Challenges;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.LocationChallengeSolving;

public class LocationChallengeSolvingQueryTests : BaseIntegrationTest
{
    public LocationChallengeSolvingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sees_every_published_challenge_marked_as_not_started_in_progress_or_solved()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var challenges = await client.GetFromJsonAsync<PageResult<AvailableLocationChallengeDto>>(
            "/api/games/location-challenges/available?pageSize=100", JsonOptions);

        var explorersAttempts = LocationChallengeAttemptSeed.All.Where(attempt => attempt.ExplorerId == WellKnownUsers.Explorer).ToList();
        var expected = LocationChallengeSeed.All
            .Where(challenge => challenge.Status == ChallengeStatus.Published)
            .Select(challenge => new AvailableLocationChallengeDto(
                challenge.Id,
                challenge.Name,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude),
                challenge.Xp,
                explorersAttempts.Any(attempt => attempt.LocationChallengeId == challenge.Id && attempt.CompletedAt is null),
                ChallengeProgressSeed.All.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == WellKnownUsers.Explorer && progress.IsSolved()),
                explorersAttempts
                    .Where(attempt => attempt.LocationChallengeId == challenge.Id)
                    .Sum(attempt => attempt.RevealedHiddenPointIds.Count),
                challenge.HiddenPoints.Count));
        challenges!.Items.Should().BeEquivalentTo(expected, options => options.ComparingRecordsByMembers());
        challenges.Items.Should().Contain(challenge => challenge.Id == LocationChallengeSeed.PublishedRiversideDetails.Id
            && !challenge.HasAttemptInProgress && !challenge.IsSolved);
        challenges.Items.Should().Contain(challenge => challenge.Id == LocationChallengeSeed.PublishedBridgeViews.Id
            && challenge.HasAttemptInProgress && !challenge.IsSolved
            && challenge.FoundHiddenPointCount == LocationChallengeAttemptSeed.ExplorersOpenBridgeViewsWithFirstPointRevealed.RevealedHiddenPointIds.Count
            && challenge.HiddenPointCount == LocationChallengeSeed.PublishedBridgeViews.HiddenPoints.Count);
        challenges.Items.Should().Contain(challenge => challenge.Id == LocationChallengeSeed.PublishedSquareStatues.Id
            && !challenge.HasAttemptInProgress && challenge.IsSolved);
        challenges.Items.Should().NotContain(challenge => challenge.Id == LocationChallengeSeed.RetiredParkSculptures.Id);
    }

    [Fact]
    public async Task Search_returns_only_challenges_whose_name_contains_the_term_in_any_letter_case()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var challenges = await client.GetFromJsonAsync<PageResult<AvailableLocationChallengeDto>>(
            "/api/games/location-challenges/available?searchTerm=MOST&pageSize=100", JsonOptions);

        var expectedIds = LocationChallengeSeed.All
            .Where(challenge => challenge.Status == ChallengeStatus.Published
                && challenge.Name.Contains("most", StringComparison.OrdinalIgnoreCase))
            .Select(challenge => challenge.Id);
        challenges!.Items.Select(challenge => challenge.Id).Should().BeEquivalentTo(expectedIds);
        challenges.Items.Should().Contain(challenge => challenge.Id == LocationChallengeSeed.PublishedBridgeViews.Id);
        challenges.Items.Should().NotContain(challenge => challenge.Id == LocationChallengeSeed.PublishedRiversideDetails.Id);
    }

    public static TheoryData<AvailableLocationChallengeState, Guid[]> ExplorersChallengesByState => new()
    {
        { AvailableLocationChallengeState.Available, [LocationChallengeSeed.PublishedRiversideDetails.Id] },
        { AvailableLocationChallengeState.InProgress, [LocationChallengeSeed.PublishedBridgeViews.Id, LocationChallengeSeed.PublishedCityArcades.Id] },
        { AvailableLocationChallengeState.Completed, [LocationChallengeSeed.PublishedSquareStatues.Id] }
    };

    [Theory]
    [MemberData(nameof(ExplorersChallengesByState))]
    public async Task Filter_by_state_returns_only_the_challenges_the_explorer_has_in_that_state(
        AvailableLocationChallengeState state, Guid[] expectedIds)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var challenges = await client.GetFromJsonAsync<PageResult<AvailableLocationChallengeDto>>(
            $"/api/games/location-challenges/available?state={state}&pageSize=100", JsonOptions);

        challenges!.Items.Select(challenge => challenge.Id).Should().BeEquivalentTo(expectedIds);
    }

    public static TheoryData<AvailableLocationChallengeSort, Guid[]> PublishedChallengesInOrder => new()
    {
        {
            AvailableLocationChallengeSort.Name,
            LocationChallengeSeed.All
                .Where(challenge => challenge.Status == ChallengeStatus.Published)
                .OrderBy(challenge => challenge.Name, StringComparer.Ordinal)
                .Select(challenge => challenge.Id)
                .ToArray()
        },
        {
            AvailableLocationChallengeSort.HighestXp,
            LocationChallengeSeed.All
                .Where(challenge => challenge.Status == ChallengeStatus.Published)
                .OrderByDescending(challenge => challenge.Xp)
                .ThenBy(challenge => challenge.Name, StringComparer.Ordinal)
                .Select(challenge => challenge.Id)
                .ToArray()
        }
    };

    [Theory]
    [MemberData(nameof(PublishedChallengesInOrder))]
    public async Task Challenges_are_ordered_by_name_or_from_the_highest_xp(
        AvailableLocationChallengeSort sort, Guid[] expectedIds)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var challenges = await client.GetFromJsonAsync<PageResult<AvailableLocationChallengeDto>>(
            $"/api/games/location-challenges/available?sort={sort}&pageSize=100", JsonOptions);

        challenges!.Items.Select(challenge => challenge.Id).Should().Equal(expectedIds);
    }

    [Fact]
    public async Task Filter_applies_before_paging_so_the_total_counts_the_matches_and_the_second_page_continues_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var challenges = await client.GetFromJsonAsync<PageResult<AvailableLocationChallengeDto>>(
            "/api/games/location-challenges/available?state=InProgress&sort=Name&page=2&pageSize=1", JsonOptions);

        var inProgressIds = LocationChallengeAttemptSeed.All
            .Where(attempt => attempt.ExplorerId == WellKnownUsers.Explorer && attempt.CompletedAt is null)
            .Select(attempt => attempt.LocationChallengeId)
            .ToList();
        var inProgressByName = LocationChallengeSeed.All
            .Where(challenge => inProgressIds.Contains(challenge.Id))
            .OrderBy(challenge => challenge.Name, StringComparer.Ordinal)
            .Select(challenge => challenge.Id)
            .ToList();
        challenges!.TotalCount.Should().Be(inProgressByName.Count);
        challenges.Items.Select(challenge => challenge.Id).Should().Equal(inProgressByName[1]);
    }

    [Fact]
    public async Task Explorer_who_has_not_activated_a_challenge_gets_no_attempt_instead_of_an_error()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(
            $"/api/games/location-challenges/{LocationChallengeSeed.PublishedBridgeViews.Id}/attempt");

        response.IsSuccessStatusCode.Should().BeTrue();
        (await response.Content.ReadAsStringAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Attempt_shows_the_circle_and_every_photo_but_only_the_locations_of_revealed_hidden_points()
    {
        var challenge = LocationChallengeSeed.PublishedBridgeViews;
        var openAttempt = LocationChallengeAttemptSeed.ExplorersOpenBridgeViewsWithFirstPointRevealed;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var attempt = await client.GetFromJsonAsync<LocationChallengeAttemptDto>(
            $"/api/games/location-challenges/{challenge.Id}/attempt", JsonOptions);

        var expected = new LocationChallengeAttemptDto(
            openAttempt.Id,
            challenge.Name,
            new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude),
            openAttempt.RadiusInMeters,
            challenge.HiddenPoints
                .Select(point => openAttempt.RevealedHiddenPointIds.Contains(point.Id)
                    ? new AttemptHiddenPointDto(point.Id, point.Image, true, new LocationDto(point.Location.Latitude, point.Location.Longitude))
                    : new AttemptHiddenPointDto(point.Id, point.Image, false, null))
                .ToList(),
            null,
            null,
            null,
            null);
        attempt.Should().BeEquivalentTo(expected, options => options.ComparingRecordsByMembers());
        attempt!.HiddenPoints.Should().Contain(point => point.Location == null);
    }

    [Fact]
    public async Task Completed_attempt_shows_the_award_total_xp_and_level_recorded_in_the_explorers_progress()
    {
        var challenge = LocationChallengeSeed.PublishedSquareStatues;
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");
        var award = ExplorerExperienceSeed.SquareStatuesAward;

        var attempt = await client.GetFromJsonAsync<LocationChallengeAttemptDto>(
            $"/api/games/location-challenges/{challenge.Id}/attempt", JsonOptions);

        attempt!.Id.Should().Be(LocationChallengeAttemptSeed.ExplorerWithRecordedTotalXpsCompletedSquareStatues.Id);
        attempt.XpAward.Should().Be(new XpAwardDto(award.Amount, award.TotalAfter, 2, "Wanderer", true, award.Coins));
    }
}
