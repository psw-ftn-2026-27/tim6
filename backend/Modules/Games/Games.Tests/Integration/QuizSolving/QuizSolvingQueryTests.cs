using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.ExplorerExperiences;
using Games.Application.QuizSolving;
using Games.Application.Quizzes;
using Games.Domain.Challenges;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.QuizSolving;

public class QuizSolvingQueryTests : BaseIntegrationTest
{
    public QuizSolvingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Quiz_for_solving_arrives_without_the_marks_of_correct_answers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quiz = QuizSeed.PublishedFortressGates;

        var response = await client.GetAsync(FormattableString.Invariant(
            $"/api/games/quizzes/{quiz.Id}/solving?latitude={quiz.Location!.Latitude}&longitude={quiz.Location.Longitude}"));

        var body = await response.Content.ReadAsStringAsync();
        body.Should().NotContainEquivalentOf("isCorrect");
        var solving = await response.Content.ReadFromJsonAsync<QuizForSolvingDto>(JsonOptions);
        var expected = new QuizForSolvingDto(
            quiz.Id,
            quiz.Name,
            quiz.Instructions,
            quiz.Questions
                .Select(question => new QuestionForSolvingDto(
                    question.Text,
                    question.Options.Select(option => option.Text).ToList()))
                .ToList());
        solving.Should().BeEquivalentTo(expected, options => options.ComparingRecordsByMembers().WithStrictOrdering());
    }

    [Fact]
    public async Task Attempt_result_opened_after_a_later_award_shows_the_xp_earned_on_the_quiz_and_the_coins_total_xp_and_level_from_the_moment_of_the_attempt()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");
        var attempt = QuizAttemptSeed.ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates;
        var award = ExplorerExperienceSeed.FortressGatesAward;

        var result = await client.GetFromJsonAsync<QuizAttemptResultDto>(
            $"/api/games/quizzes/attempts/{attempt.Id}", JsonOptions);

        var expected = new QuizAttemptResultDto(
            attempt.CorrectAnswers,
            attempt.QuestionCount,
            attempt.AwardedXp,
            ChallengeProgressSeed.ExplorerWithRecordedTotalXpHalfwayThroughFortressGates.EarnedXp,
            QuizSeed.PublishedFortressGates.Xp,
            attempt.SolvedQuiz,
            new XpAwardDto(award.Amount, award.TotalAfter, 1, "Newcomer", false, award.Coins),
            null);
        result.Should().Be(expected);
    }

    [Fact]
    public async Task Partially_solved_quizzes_hold_each_published_quiz_the_explorer_submitted_but_did_not_solve_with_the_earned_and_total_xp_even_when_nothing_was_earned()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var quizzes = await client.GetFromJsonAsync<List<PartiallySolvedQuizDto>>(
            "/api/games/quizzes/partially-solved", JsonOptions);

        var expected = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer && !progress.IsSolved())
            .Join(QuizSeed.All.Where(quiz => quiz.Status == ChallengeStatus.Published),
                progress => progress.ChallengeId,
                quiz => quiz.Id,
                (progress, quiz) => new PartiallySolvedQuizDto(quiz.Id, quiz.Name, progress.EarnedXp, quiz.Xp));
        quizzes.Should().BeEquivalentTo(expected, options => options.ComparingRecordsByMembers());
        quizzes.Should().Contain(new PartiallySolvedQuizDto(
            QuizSeed.PublishedFortressGates.Id,
            QuizSeed.PublishedFortressGates.Name,
            ChallengeProgressSeed.ExplorerHalfwayThroughFortressGates.EarnedXp,
            QuizSeed.PublishedFortressGates.Xp));
        quizzes.Should().Contain(new PartiallySolvedQuizDto(
            QuizSeed.PublishedCathedralSquare.Id,
            QuizSeed.PublishedCathedralSquare.Name,
            0,
            QuizSeed.PublishedCathedralSquare.Xp));
    }

    public static TheoryData<Guid> QuizzesTheExplorerCannotTryAgain => new()
    {
        QuizSeed.PublishedMuseumStreet.Id,
        QuizSeed.PublishedOldTown.Id,
        QuizSeed.RetiredRiversideParks.Id,
        QuizSeed.ArchivedWinterFair.Id,
        QuizSeed.PublishedSynagogueYard.Id
    };

    [Theory]
    [MemberData(nameof(QuizzesTheExplorerCannotTryAgain))]
    public async Task Partially_solved_quizzes_leave_out_a_solved_quiz_a_quiz_without_progress_a_retired_or_archived_quiz_and_another_explorers_quiz(
        Guid quizId)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var quizzes = await client.GetFromJsonAsync<List<PartiallySolvedQuizDto>>(
            "/api/games/quizzes/partially-solved", JsonOptions);

        quizzes.Should().NotContain(quiz => quiz.Id == quizId);
    }

    [Fact]
    public async Task Quiz_opened_from_too_far_away_is_refused()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quiz = QuizSeed.PublishedFortressGates;

        var response = await client.GetAsync(FormattableString.Invariant(
            $"/api/games/quizzes/{quiz.Id}/solving?latitude={quiz.Location!.Latitude + 0.01}&longitude={quiz.Location.Longitude}"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Quiz_that_does_not_exist_cannot_be_opened()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(
            $"/api/games/quizzes/{Guid.NewGuid()}/solving?latitude=45.2520&longitude=19.8610");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Quiz_the_explorer_already_solved_cannot_be_opened_again()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quiz = QuizSeed.PublishedMuseumStreet;

        var response = await client.GetAsync(FormattableString.Invariant(
            $"/api/games/quizzes/{quiz.Id}/solving?latitude={quiz.Location!.Latitude}&longitude={quiz.Location.Longitude}"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Explorer_cannot_see_the_result_of_another_explorers_attempt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync(
            $"/api/games/quizzes/attempts/{QuizAttemptSeed.ExplorerWithRecordedTotalXpHalfCorrectOnFortressGates.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Result_of_the_attempt_that_completed_a_plan_shows_the_plan_bonus()
    {
        var client = Factory.CreateClientFor(GamePlanSeed.ExplorerWithEndedPlans, "explorer");
        var bonus = GamePlanSeed.SucceededPlanOfExplorerWithEndedPlans.BonusAward!;

        var result = await client.GetFromJsonAsync<QuizAttemptResultDto>(
            $"/api/games/quizzes/attempts/{QuizAttemptSeed.ExplorerWithEndedPlansSolvedMuseumStreet.Id}", JsonOptions);

        result!.PlanBonus.Should().Be(XpAwardDto.From(bonus.Amount, bonus.TotalBefore, bonus.TotalAfter, bonus.Coins));
    }

    [Fact]
    public async Task Result_of_another_challenge_of_the_plan_shows_no_plan_bonus()
    {
        var client = Factory.CreateClientFor(GamePlanSeed.ExplorerWithEndedPlans, "explorer");

        var result = await client.GetFromJsonAsync<QuizAttemptResultDto>(
            $"/api/games/quizzes/attempts/{QuizAttemptSeed.ExplorerWithEndedPlansSolvedFortressGates.Id}", JsonOptions);

        result!.PlanBonus.Should().BeNull();
    }
}
