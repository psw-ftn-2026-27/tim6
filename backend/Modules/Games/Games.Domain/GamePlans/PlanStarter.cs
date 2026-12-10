using Games.Domain.Challenges;
using Shared.Domain.Exceptions;

namespace Games.Domain.GamePlans;

// Whether the explorer already plays a plan needs data beyond one plan, so the rule for starting
// one lives here (P1).
public sealed class PlanStarter
{
    public GamePlan Start(Guid explorerId, GamePlan? activePlan, Location start, Location end,
        int availableMinutes, IReadOnlyList<Guid> challengeIds, DateTime startedAt)
    {
        if (activePlan is not null)
        {
            throw new DomainException("You already have an active plan.");
        }

        return new GamePlan(explorerId, start, end, availableMinutes, challengeIds, startedAt);
    }
}
