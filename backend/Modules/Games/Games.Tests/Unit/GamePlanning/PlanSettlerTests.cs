using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.GamePlanning;

public class PlanSettlerTests
{
    private static readonly DateTime StartedAt = new(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();

    [Fact]
    public void Plan_completed_by_solving_its_last_challenge_awards_the_bonus_in_xp_and_coins_and_records_it_with_that_challenge()
    {
        var plan = Plan(First, Second);
        var experience = new ExplorerExperience(plan.ExplorerId, 100);
        var account = new CoinAccount(plan.ExplorerId, 100);

        new PlanSettler().Settle(plan, experience, account, [First, Second], BothSolved(), StartedAt.AddMinutes(30), Second);

        plan.Status.Should().Be(GamePlanStatus.Succeeded);
        experience.TotalXp.Should().Be(100 + PlanSettler.BonusXp);
        plan.BonusAward.Should().Be(new XpAward(PlanSettler.BonusXp, 100, 100 + PlanSettler.BonusXp));
        plan.CompletedByChallengeId.Should().Be(Second);
        account.Balance().Should().Be(100 + PlanSettler.BonusXp);
        account.Changes[^1].Reason.Should().Be(new CoinReason(CoinReasonKind.Plan, null));
    }

    [Fact]
    public void Plan_whose_challenges_are_all_retired_is_cancelled_without_a_bonus()
    {
        var plan = Plan(First, Second);
        var experience = new ExplorerExperience(plan.ExplorerId, 100);
        var account = new CoinAccount(plan.ExplorerId, 100);

        new PlanSettler().Settle(plan, experience, account, [], new Dictionary<Guid, DateTime>(), StartedAt.AddMinutes(30), null);

        plan.Status.Should().Be(GamePlanStatus.Cancelled);
        plan.BonusAward.Should().BeNull();
        experience.TotalXp.Should().Be(100);
    }

    [Fact]
    public void Bonus_is_awarded_at_most_once_per_plan()
    {
        var plan = Plan(First, Second);
        var experience = new ExplorerExperience(plan.ExplorerId, 100);
        var account = new CoinAccount(plan.ExplorerId, 100);
        var settler = new PlanSettler();
        settler.Settle(plan, experience, account, [First, Second], BothSolved(), StartedAt.AddMinutes(30), Second);

        var act = () => settler.Settle(plan, experience, account, [First, Second], BothSolved(), StartedAt.AddMinutes(31), Second);

        act.Should().Throw<DomainException>();
        experience.TotalXp.Should().Be(100 + PlanSettler.BonusXp);
    }

    private static Dictionary<Guid, DateTime> BothSolved()
    {
        return new Dictionary<Guid, DateTime>
        {
            [First] = StartedAt.AddMinutes(10),
            [Second] = StartedAt.AddMinutes(20)
        };
    }

    // A sixty-minute plan with the challenges in the given order.
    private static GamePlan Plan(params Guid[] challengeIds)
    {
        var request = new PlanRequest(new Location(45.25, 19.84), new Location(45.25, 19.86), 60,
            [ChallengeTheme.Sights]);

        return new GamePlan(Guid.NewGuid(), request, challengeIds, StartedAt);
    }
}
