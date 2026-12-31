using FluentAssertions;
using Games.Domain.ChallengeProgresses;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.ExplorerExperiences;

public class ExperienceAwardingTests
{
    private static readonly DateTime Moment = new(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);

    private static ChallengeProgress CreateProgressWithEarnedXp(int earnedXp, bool solved)
    {
        var progress = new ChallengeProgress(Guid.NewGuid(), Guid.NewGuid());
        progress.RecordResult(earnedXp, solved, Moment);
        return progress;
    }

    [Fact]
    public void Repeated_quiz_attempt_raises_the_total_xp_and_the_coins_only_by_the_xp_above_what_was_earned_on_the_quiz_before()
    {
        var progress = CreateProgressWithEarnedXp(40, false);
        var experience = new ExplorerExperience(progress.TouristId, 200);
        var account = new CoinAccount(progress.TouristId, 200);

        var award = new ExperienceAwarding().Award(progress, experience, account, "Kapije tvrđave", 70, false, Moment);

        award.Should().Be(new XpAward(30, 200, 230));
        experience.TotalXp.Should().Be(230);
        account.Balance().Should().Be(230);
    }

    [Fact]
    public void Total_xp_and_coins_stay_the_same_when_the_progress_rejects_the_result_of_a_solved_challenge()
    {
        var progress = CreateProgressWithEarnedXp(100, true);
        var experience = new ExplorerExperience(progress.TouristId, 200);
        var account = new CoinAccount(progress.TouristId, 200);

        var awarding = () => new ExperienceAwarding().Award(progress, experience, account, "Kapije tvrđave", 100, true, Moment);

        awarding.Should().Throw<DomainException>();
        experience.TotalXp.Should().Be(200);
        account.Balance().Should().Be(200);
    }
}
