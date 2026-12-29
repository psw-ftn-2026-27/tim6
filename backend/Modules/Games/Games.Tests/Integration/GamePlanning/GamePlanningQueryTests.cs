using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.GamePlanning;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GamePlanning;

public class GamePlanningQueryTests : BaseIntegrationTest
{
    // A walk from the old town to the fortress that passes by published, unpublished and solved challenges.
    private const string SuggestionUrl = "/api/games/game-plan/suggestion"
        + "?startLatitude=45.2560&startLongitude=19.8420&endLatitude=45.2520&endLongitude=19.8650"
        + "&themes=Action&themes=Calm&themes=Food&themes=Sights";

    public GamePlanningQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Plan_holds_published_quizzes_and_location_challenges_the_explorer_has_not_solved()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var suggestion = await client.GetFromJsonAsync<PlanSuggestionDto>(
            $"{SuggestionUrl}&availableMinutes=480", JsonOptions);

        suggestion!.Outcome.Should().Be(PlanOutcome.Plan);
        suggestion.Challenges.Should().Contain(challenge =>
            challenge.Id == QuizSeed.PublishedOldTown.Id && challenge.Kind == ChallengeKind.Quiz);
        suggestion.Challenges.Should().Contain(challenge =>
            challenge.Id == LocationChallengeSeed.PublishedCityArcades.Id
            && challenge.Kind == ChallengeKind.LocationChallenge);

        var unpublishedIds = QuizSeed.All.Cast<ThemedChallenge>()
            .Concat(LocationChallengeSeed.All)
            .Where(challenge => challenge.Status != ChallengeStatus.Published)
            .Select(challenge => challenge.Id);
        var solvedIds = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer && progress.IsSolved())
            .Select(progress => progress.ChallengeId);
        suggestion.Challenges.Select(challenge => challenge.Id).Should().NotIntersectWith(unpublishedIds.Concat(solvedIds));
    }

    [Fact]
    public async Task Active_plan_marks_the_solved_challenge_and_leaves_out_the_retired_one()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var plan = await client.GetFromJsonAsync<ActivePlanDto>("/api/games/game-plan/active", JsonOptions);

        plan!.Id.Should().Be(GamePlanSeed.ExplorerActivePlan.Id);
        plan.Steps.Select(step => (step.ChallengeId, step.IsSolved)).Should().Equal(
            (QuizSeed.PublishedFortressGates.Id, false),
            (QuizSeed.PublishedMuseumStreet.Id, true));
        plan.NextChallengeId.Should().Be(QuizSeed.PublishedFortressGates.Id);
    }

    [Fact]
    public async Task Explorer_without_a_plan_gets_an_empty_answer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync("/api/games/game-plan/active");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Plan_shorter_than_15_minutes_cannot_be_suggested()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"{SuggestionUrl}&availableMinutes=14");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Anonymous_user_cannot_get_a_plan()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"{SuggestionUrl}&availableMinutes=480");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_get_a_plan()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"{SuggestionUrl}&availableMinutes=480");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task History_holds_only_the_explorers_own_ended_plans_the_newest_first()
    {
        var explorerId = GamePlanSeed.ExplorerWithEndedPlans;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<EndedPlanDto>>("/api/games/game-plan/history", JsonOptions);

        var expectedIds = GamePlanSeed.All
            .Where(plan => plan.ExplorerId == explorerId && plan.Status != GamePlanStatus.Active)
            .OrderByDescending(plan => plan.StartedAt)
            .Select(plan => plan.Id);
        history!.Items.Select(plan => plan.Id).Should().Equal(expectedIds);
        history.TotalCount.Should().Be(expectedIds.Count());
    }

    [Fact]
    public async Task History_page_holds_only_the_plans_of_that_page()
    {
        var explorerId = GamePlanSeed.ExplorerWithEndedPlans;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<EndedPlanDto>>(
            "/api/games/game-plan/history?page=2&pageSize=1", JsonOptions);

        var endedPlans = GamePlanSeed.All
            .Where(plan => plan.ExplorerId == explorerId && plan.Status != GamePlanStatus.Active)
            .OrderByDescending(plan => plan.StartedAt)
            .ToList();
        history!.Items.Select(plan => plan.Id).Should().Equal(endedPlans[1].Id);
        history.TotalCount.Should().Be(endedPlans.Count);
    }

    [Fact]
    public async Task Last_outcome_is_the_explorers_newest_ended_plan()
    {
        var explorerId = GamePlanSeed.ExplorerWithEndedPlans;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var outcome = await client.GetFromJsonAsync<EndedPlanDto>("/api/games/game-plan/last-outcome", JsonOptions);

        var newest = GamePlanSeed.All
            .Where(plan => plan.ExplorerId == explorerId && plan.Status != GamePlanStatus.Active)
            .MaxBy(plan => plan.StartedAt)!;
        outcome!.Id.Should().Be(newest.Id);
        outcome.Status.Should().Be(newest.Status);
        outcome.BonusXp.Should().Be(newest.BonusAward?.Amount);
    }

    [Fact]
    public async Task Explorer_who_has_not_ended_a_plan_gets_no_last_outcome()
    {
        var client = Factory.CreateClientFor(GamePlanSeed.ExplorerWithAPlanOfOneUnsolvedQuiz, "explorer");

        var response = await client.GetAsync("/api/games/game-plan/last-outcome");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Theory]
    [InlineData("/api/games/game-plan/last-outcome")]
    [InlineData("/api/games/game-plan/history")]
    public async Task Anonymous_user_cannot_read_ended_plans(string url)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("/api/games/game-plan/last-outcome")]
    [InlineData("/api/games/game-plan/history")]
    public async Task Administrator_cannot_read_ended_plans(string url)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
