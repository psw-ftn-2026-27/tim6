using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Games.Domain.GamePlans;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.GamePlans;

public class PlanStarterTests
{
    [Fact]
    public void Explorer_with_an_active_plan_cannot_start_another()
    {
        var explorerId = Guid.NewGuid();
        var request = new PlanRequest(new Location(45.25, 19.84), new Location(45.25, 19.86), 60,
            [ChallengeTheme.Sights]);
        var activePlan = new GamePlan(explorerId, request, [Guid.NewGuid()], DateTime.UtcNow);

        var act = () => new PlanStarter().Start(explorerId, activePlan, request, [Guid.NewGuid()], DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }
}
