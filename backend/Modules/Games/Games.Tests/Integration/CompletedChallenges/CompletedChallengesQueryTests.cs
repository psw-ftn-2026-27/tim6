using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.CompletedChallenges;
using Games.Contracts;
using Games.Tests.Integration.Seeds;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.CompletedChallenges;

public sealed class CompletedChallengesQueryTests : BaseIntegrationTest
{
    public CompletedChallengesQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_who_solved_a_social_challenge_a_location_challenge_and_a_quiz_gets_all_three_with_what_they_earned()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        var socialChallenge = SocialChallengeSeed.PublishedRiversidePicnic;
        var socialProgress = ChallengeProgressSeed.ExplorerSolvedRiversidePicnic;
        var locationChallenge = LocationChallengeSeed.PublishedSquareStatues;
        var locationProgress = ChallengeProgressSeed.ExplorerSolvedSquareStatues;
        var quiz = QuizSeed.PublishedMuseumStreet;
        var quizProgress = ChallengeProgressSeed.ExplorerSolvedMuseumStreet;
        completed.Should().BeEquivalentTo(
        [
            new CompletedChallengeDto(WellKnownUsers.Explorer, socialChallenge.Id, socialChallenge.Name,
                ChallengeKind.SocialChallenge, socialProgress.EarnedXp, socialProgress.SolvedAt!.Value),
            new CompletedChallengeDto(WellKnownUsers.Explorer, locationChallenge.Id, locationChallenge.Name,
                ChallengeKind.LocationChallenge, locationProgress.EarnedXp, locationProgress.SolvedAt!.Value),
            new CompletedChallengeDto(WellKnownUsers.Explorer, quiz.Id, quiz.Name,
                ChallengeKind.Quiz, quizProgress.EarnedXp, quizProgress.SolvedAt!.Value)
        ]);
    }

    [Fact]
    public async Task Quiz_solved_only_partly_correctly_is_not_among_the_completed_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        completed.Should().NotContain(challenge => challenge.ChallengeId == QuizSeed.PublishedFortressGates.Id);
    }

    [Fact]
    public async Task Challenge_archived_after_the_explorer_solved_it_stays_among_the_completed_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        completed.Should().Contain(challenge => challenge.ChallengeId == QuizSeed.ArchivedFortressLegends.Id);
    }

    [Fact]
    public async Task Solved_progress_whose_challenge_no_longer_exists_is_not_among_the_completed_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        completed.Should().NotContain(challenge =>
            challenge.ChallengeId == ChallengeProgressSeed.SecondExplorerSolvedDeletedChallenge.ChallengeId);
    }

    [Fact]
    public async Task Completed_challenges_are_ordered_from_the_most_recently_solved()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        var expectedIds = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer && progress.SolvedAt != null)
            .OrderByDescending(progress => progress.SolvedAt)
            .Select(progress => progress.ChallengeId);
        completed!.Select(challenge => challenge.ChallengeId).Should().Equal(expectedIds);
    }

    [Fact]
    public async Task Challenge_solved_by_another_explorer_is_not_among_the_explorers_completed_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        completed.Should().NotContain(challenge => challenge.ChallengeId == QuizSeed.ArchivedFortressLegends.Id);
    }

    [Fact]
    public async Task Explorer_without_a_completed_challenge_gets_an_empty_list()
    {
        var client = Factory.CreateClientFor(Guid.NewGuid(), "explorer");

        var completed = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);

        completed.Should().BeEmpty();
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_completed_challenges()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/games/completed-challenges");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_completed_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/games/completed-challenges");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Each_user_gets_exactly_their_own_completed_challenges_and_a_user_without_any_gets_an_empty_list()
    {
        var userWithoutCompletedChallenges = Guid.NewGuid();
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var completed = await gamesApi.GetCompletedChallengesByUsersAsync(
            [WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer, userWithoutCompletedChallenges]);

        completed[WellKnownUsers.Explorer].Select(challenge => challenge.ChallengeId).Should().BeEquivalentTo(
            [SocialChallengeSeed.PublishedRiversidePicnic.Id, LocationChallengeSeed.PublishedSquareStatues.Id, QuizSeed.PublishedMuseumStreet.Id]);
        completed[WellKnownUsers.SecondExplorer].Should().Equal(
            new CompletedChallengeSummary(QuizSeed.ArchivedFortressLegends.Id, QuizSeed.ArchivedFortressLegends.Name));
        completed[userWithoutCompletedChallenges].Should().BeEmpty();
    }

    [Fact]
    public async Task Contract_returns_the_same_challenges_as_the_explorers_list()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var explorersList = await client.GetFromJsonAsync<List<CompletedChallengeDto>>("/api/games/completed-challenges", JsonOptions);
        using var scope = Factory.Services.CreateScope();
        var gamesApi = scope.ServiceProvider.GetRequiredService<IGamesApi>();

        var completed = await gamesApi.GetCompletedChallengesByUsersAsync([WellKnownUsers.Explorer]);

        completed[WellKnownUsers.Explorer].Select(challenge => challenge.ChallengeId).Should().BeEquivalentTo(
            explorersList!.Select(challenge => challenge.ChallengeId));
    }
}
