using Games.Domain.GamePlans;

namespace Games.Application.GamePlans;

public interface IGamePlanRepository
{
    // Null when the explorer has no active plan.
    Task<GamePlan?> GetActiveByExplorerAsync(Guid explorerId);
    void Add(GamePlan plan);
}
