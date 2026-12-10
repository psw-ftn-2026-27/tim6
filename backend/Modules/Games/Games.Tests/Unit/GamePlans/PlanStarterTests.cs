using FluentAssertions;
using Games.Domain.Challenges;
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
        var start = new Location(45.25, 19.84);
        var end = new Location(45.25, 19.86);
        var activePlan = new GamePlan(explorerId, start, end, 60, [Guid.NewGuid()], DateTime.UtcNow);

        var act = () => new PlanStarter().Start(explorerId, activePlan, start, end, 60, [Guid.NewGuid()],
            DateTime.UtcNow);

        act.Should().Throw<DomainException>();
    }
}
