using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.GamePlanning;
using Games.Application.QuizSolving;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.QuizSolving;

public class QuizSolvingCommandTests : BaseIntegrationTest
{
    private static readonly LocationDto AtFortressGates = new(45.2520, 19.8610);
    private static readonly LocationDto FarFromFortressGates = new(45.2620, 19.8610);
    private static readonly LocationDto AtMuseumStreet = new(45.2560, 19.8470);
    private static readonly LocationDto AtOldTown = new(45.2551, 19.8451);

    private static readonly List<SelectedAnswerDto> AllCorrectFortressGatesAnswers = [new(0, 0), new(1, 0)];
    private static readonly List<SelectedAnswerDto> AllWrongFortressGatesAnswers = [new(0, 1), new(1, 1)];

    public QuizSolvingCommandTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Nearby_explorer_submits_answers_and_the_attempt_and_the_progress_with_the_awarded_xp_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quizId = QuizSeed.PublishedFortressGates.Id;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.QuizAttempts.Count();

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{quizId}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var attemptId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.QuizAttempts.Count().Should().Be(attemptCountBefore + 1);
        var attempt = assertContext.QuizAttempts.Single(stored => stored.Id == attemptId);
        attempt.QuizId.Should().Be(quizId);
        attempt.TouristId.Should().Be(WellKnownUsers.Explorer);
        attempt.Answers.Select(answer => new SelectedAnswerDto(answer.QuestionIndex, answer.OptionIndex))
            .Should().Equal(AllCorrectFortressGatesAnswers);
        attempt.AwardedXp.Should().Be(50);
        attempt.SolvedQuiz.Should().BeTrue();
        var progress = assertContext.ChallengeProgresses.Single(stored =>
            stored.Id == ChallengeProgressSeed.ExplorerHalfwayThroughFortressGates.Id);
        progress.EarnedXp.Should().Be(QuizSeed.PublishedFortressGates.Xp);
        progress.SolvedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task First_attempt_on_a_quiz_starts_the_explorers_progress_on_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quiz = QuizSeed.PublishedOldTown;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{quiz.Id}/attempts",
            new SubmitAttemptDto(AtOldTown, [new SelectedAnswerDto(0, 0)]), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var progress = assertContext.ChallengeProgresses.Single(stored =>
            stored.ChallengeId == quiz.Id && stored.TouristId == WellKnownUsers.Explorer);
        progress.EarnedXp.Should().Be(quiz.Xp);
        progress.SolvedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Explorer_without_a_recorded_total_xp_gets_one_of_the_xp_earned_before_plus_the_award_and_the_attempt_records_the_award()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var earnedBefore = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer)
            .Sum(progress => progress.EarnedXp);
        var awardedXp = QuizSeed.PublishedFortressGates.Xp - ChallengeProgressSeed.ExplorerHalfwayThroughFortressGates.EarnedXp;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedFortressGates.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var attemptId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var experience = assertContext.ExplorerExperiences.Single(stored => stored.TouristId == WellKnownUsers.Explorer);
        experience.TotalXp.Should().Be(earnedBefore + awardedXp);
        var attempt = assertContext.QuizAttempts.Single(stored => stored.Id == attemptId);
        attempt.XpAward.Should().Be(new XpAward(awardedXp, earnedBefore, earnedBefore + awardedXp));
    }

    [Fact]
    public async Task Explorer_with_a_recorded_total_xp_gets_exactly_the_award_added_to_it_and_no_second_total_is_stored()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");
        var totalBefore = ExplorerExperienceSeed.ExperienceOfExplorerWithRecordedTotalXp.TotalXp;
        var awardedXp = QuizSeed.PublishedFortressGates.Xp
            - ChallengeProgressSeed.ExplorerWithRecordedTotalXpHalfwayThroughFortressGates.EarnedXp;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedFortressGates.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var attemptId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var experience = assertContext.ExplorerExperiences
            .Where(stored => stored.TouristId == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .Should().ContainSingle().Subject;
        experience.TotalXp.Should().Be(totalBefore + awardedXp);
        var attempt = assertContext.QuizAttempts.Single(stored => stored.Id == attemptId);
        attempt.XpAward.Should().Be(new XpAward(awardedXp, totalBefore, totalBefore + awardedXp));
    }

    [Fact]
    public async Task Attempt_with_no_correct_answer_records_an_award_of_no_xp_and_no_coins_and_leaves_the_total_xp_unchanged()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");
        var totalBefore = ExplorerExperienceSeed.ExperienceOfExplorerWithRecordedTotalXp.TotalXp;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedFortressGates.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllWrongFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var attemptId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var attempt = assertContext.QuizAttempts.Single(stored => stored.Id == attemptId);
        attempt.CorrectAnswers.Should().Be(0);
        attempt.XpAward.Should().Be(new XpAward(0, totalBefore, totalBefore));
        assertContext.ChallengeProgresses
            .Single(stored => stored.Id == ChallengeProgressSeed.ExplorerWithRecordedTotalXpHalfwayThroughFortressGates.Id)
            .LastXpAward.Should().Be(new XpAward(0, totalBefore, totalBefore));
        assertContext.ExplorerExperiences
            .Single(stored => stored.TouristId == ExplorerExperienceSeed.ExplorerWithRecordedTotalXp)
            .TotalXp.Should().Be(totalBefore);
    }

    [Fact]
    public async Task Answers_for_a_quiz_that_does_not_exist_are_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.QuizAttempts.Count();

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{Guid.NewGuid()}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.QuizAttempts.Count().Should().Be(attemptCountBefore);
    }

    [Fact]
    public async Task Answers_sent_from_too_far_away_are_rejected_and_no_attempt_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.QuizAttempts.Count();

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedFortressGates.Id}/attempts",
            new SubmitAttemptDto(FarFromFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.QuizAttempts.Count().Should().Be(attemptCountBefore);
    }

    [Fact]
    public async Task Answers_for_an_already_solved_quiz_are_rejected_and_no_attempt_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var attemptCountBefore = arrangeContext.QuizAttempts.Count();

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedMuseumStreet.Id}/attempts",
            new SubmitAttemptDto(AtMuseumStreet, [new SelectedAnswerDto(0, 0)]), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.QuizAttempts.Count().Should().Be(attemptCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_submit_answers()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedFortressGates.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_submit_answers()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedFortressGates.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Solving_the_last_quiz_left_in_a_plan_before_its_deadline_ends_the_plan_as_succeeded_and_awards_the_bonus()
    {
        var explorerId = GamePlanSeed.ExplorerOneQuizFromFinishingAPlan;
        var client = Factory.CreateClientFor(explorerId, "explorer");
        var totalBeforeBonus = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == explorerId)
            .Sum(progress => progress.EarnedXp) + QuizSeed.PublishedOldTown.Xp;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{QuizSeed.PublishedOldTown.Id}/attempts",
            new SubmitAttemptDto(AtOldTown, [new SelectedAnswerDto(0, 0)]), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var plan = assertContext.GamePlans.Single(stored => stored.Id == GamePlanSeed.ActivePlanOneQuizFromFinishing.Id);
        plan.Status.Should().Be(GamePlanStatus.Succeeded);
        plan.BonusAward.Should().Be(new XpAward(PlanSettler.BonusXp, totalBeforeBonus, totalBeforeBonus + PlanSettler.BonusXp));
        plan.CompletedByChallengeId.Should().Be(QuizSeed.PublishedOldTown.Id);
        assertContext.ExplorerExperiences.Single(stored => stored.TouristId == explorerId)
            .TotalXp.Should().Be(totalBeforeBonus + PlanSettler.BonusXp);
        Factory.Jobs.Cancelled.Should().Contain(new RecordedJob(PlanDeadlineJobHandler.Name, plan.Id, null));
    }

    [Fact]
    public async Task First_award_to_an_explorer_with_earlier_xp_but_no_coin_account_stores_the_xp_from_before_it_as_the_starting_balance_and_the_award_as_a_change()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var quiz = QuizSeed.PublishedFortressGates;
        var earnedBefore = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer)
            .Sum(progress => progress.EarnedXp);
        var awardedXp = quiz.Xp - ChallengeProgressSeed.ExplorerHalfwayThroughFortressGates.EarnedXp;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{quiz.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var account = assertContext.CoinAccounts.Single(stored => stored.TouristId == WellKnownUsers.Explorer);
        account.Changes.Select(change => (change.Amount, change.Reason)).Should().BeEquivalentTo(new[]
        {
            (earnedBefore, new CoinReason(CoinReasonKind.StartingBalance, null)),
            (awardedXp, new CoinReason(CoinReasonKind.Challenge, quiz.Name))
        });
    }

    [Fact]
    public async Task Award_to_an_explorer_with_a_coin_account_adds_one_change_to_it_and_no_second_account_or_starting_balance_is_stored()
    {
        var seeded = CoinAccountSeed.AccountOfExplorerWithRecordedTotalXp;
        var client = Factory.CreateClientFor(seeded.TouristId, "explorer");
        var quiz = QuizSeed.PublishedFortressGates;
        var awardedXp = quiz.Xp - ChallengeProgressSeed.ExplorerWithRecordedTotalXpHalfwayThroughFortressGates.EarnedXp;

        var response = await client.PostAsJsonAsync($"/api/games/quizzes/{quiz.Id}/attempts",
            new SubmitAttemptDto(AtFortressGates, AllCorrectFortressGatesAnswers), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var account = assertContext.CoinAccounts.Where(stored => stored.TouristId == seeded.TouristId)
            .Should().ContainSingle().Subject;
        var added = account.Changes.ExceptBy(seeded.Changes.Select(change => change.Id), change => change.Id)
            .Should().ContainSingle().Subject;
        added.Amount.Should().Be(awardedXp);
        added.Reason.Should().Be(new CoinReason(CoinReasonKind.Challenge, quiz.Name));
        account.Balance().Should().Be(seeded.Balance() + awardedXp);
    }
}
