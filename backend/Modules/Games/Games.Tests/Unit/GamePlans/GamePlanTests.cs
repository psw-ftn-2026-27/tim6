using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.GamePlans;

public class GamePlanTests
{
    private static readonly DateTime StartedAt = new(2026, 11, 1, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();
    private static readonly Guid Third = Guid.NewGuid();
    private static readonly Dictionary<Guid, DateTime> NothingSolved = [];

    [Fact]
    public void Deadline_is_the_start_plus_the_available_time()
    {
        var plan = Plan(First);

        plan.Deadline.Should().Be(StartedAt.AddMinutes(60));
    }

    [Fact]
    public void Plan_without_a_challenge_cannot_be_made()
    {
        var act = () => Plan();

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(3599, true)]
    [InlineData(3600, false)]
    [InlineData(3601, false)]
    public void Challenge_is_solved_in_the_plan_only_between_its_start_and_deadline(int secondsAfterStart, bool isSolved)
    {
        var plan = Plan(First);
        var solvedAt = new Dictionary<Guid, DateTime> { [First] = StartedAt.AddSeconds(secondsAfterStart) };

        var progress = plan.Progress([First], solvedAt);

        progress.Steps.Should().Equal(new PlanStepProgress(First, isSolved));
    }

    [Fact]
    public void Challenges_solved_in_any_order_count_and_the_next_one_is_the_first_unsolved()
    {
        var plan = Plan(First, Second, Third);
        var solvedAt = new Dictionary<Guid, DateTime>
        {
            [Third] = StartedAt.AddMinutes(10),
            [First] = StartedAt.AddMinutes(20)
        };

        var progress = plan.Progress([First, Second, Third], solvedAt);

        progress.SolvedCount.Should().Be(2);
        progress.TotalCount.Should().Be(3);
        progress.NextChallengeId.Should().Be(Second);
    }

    [Fact]
    public void Challenge_that_is_no_longer_published_counts_neither_as_solved_nor_in_the_total()
    {
        var plan = Plan(First, Second);
        var solvedAt = new Dictionary<Guid, DateTime> { [First] = StartedAt.AddMinutes(10) };

        var progress = plan.Progress([Second], solvedAt);

        progress.Steps.Should().Equal(new PlanStepProgress(Second, false));
        progress.SolvedCount.Should().Be(0);
        progress.TotalCount.Should().Be(1);
    }

    [Fact]
    public void Abandoned_plan_cannot_be_abandoned_again()
    {
        var plan = Plan(First);
        plan.Abandon(StartedAt.AddMinutes(10), [First], NothingSolved);

        var act = () => plan.Abandon(StartedAt.AddMinutes(20), [First], NothingSolved);

        act.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(40, 50, GamePlanStatus.Succeeded)]
    [InlineData(70, 75, GamePlanStatus.Active)]
    [InlineData(40, 60, GamePlanStatus.Active)]
    public void Plan_succeeds_only_when_every_challenge_left_is_solved_before_the_deadline(int secondSolvedAfterMinutes,
        int settledAfterMinutes, GamePlanStatus expected)
    {
        var plan = Plan(First, Second);
        var solvedAt = new Dictionary<Guid, DateTime>
        {
            [First] = StartedAt.AddMinutes(10),
            [Second] = StartedAt.AddMinutes(secondSolvedAfterMinutes)
        };

        plan.Settle([First, Second], solvedAt, StartedAt.AddMinutes(settledAfterMinutes));

        plan.Status.Should().Be(expected);
    }

    [Fact]
    public void Plan_whose_challenges_are_all_retired_is_cancelled()
    {
        var plan = Plan(First, Second);

        plan.Settle([], NothingSolved, StartedAt.AddMinutes(10));

        plan.Status.Should().Be(GamePlanStatus.Cancelled);
    }

    [Fact]
    public void Plan_left_with_only_solved_challenges_after_a_retirement_succeeds()
    {
        var plan = Plan(First, Second);
        var solvedAt = new Dictionary<Guid, DateTime> { [First] = StartedAt.AddMinutes(10) };

        plan.Settle([First], solvedAt, StartedAt.AddMinutes(20));

        plan.Status.Should().Be(GamePlanStatus.Succeeded);
    }

    [Fact]
    public void Active_plan_expires_as_failed_at_its_deadline_whenever_the_job_runs()
    {
        var plan = Plan(First);

        plan.Expire([First], NothingSolved);

        plan.Status.Should().Be(GamePlanStatus.Failed);
        plan.EndedAt.Should().Be(plan.Deadline);
    }

    [Fact]
    public void Expiry_leaves_an_ended_plan_as_it_was()
    {
        var plan = Plan(First);
        var abandonedAt = StartedAt.AddMinutes(10);
        plan.Abandon(abandonedAt, [First], NothingSolved);

        plan.Expire([First], NothingSolved);

        plan.Status.Should().Be(GamePlanStatus.Abandoned);
        plan.EndedAt.Should().Be(abandonedAt);
    }

    [Fact]
    public void Ended_plan_records_how_many_of_its_published_challenges_were_solved_in_it()
    {
        var plan = Plan(First, Second, Third);
        var solvedAt = new Dictionary<Guid, DateTime>
        {
            [First] = StartedAt.AddMinutes(10),
            [Third] = StartedAt.AddMinutes(90)
        };

        plan.Expire([First, Second], solvedAt);

        plan.SolvedCount.Should().Be(1);
        plan.TotalCount.Should().Be(2);
    }

    // A sixty-minute plan with the challenges in the given order.
    private static GamePlan Plan(params Guid[] challengeIds)
    {
        var request = new PlanRequest(new Location(45.25, 19.84), new Location(45.25, 19.86), 60,
            [ChallengeTheme.Sights]);

        return new GamePlan(Guid.NewGuid(), request, challengeIds, StartedAt);
    }
}
