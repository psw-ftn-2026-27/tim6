using Games.Domain.GamePlans;

namespace Games.Application.GamePlans;

public interface IGamePlanRepository
{
    Task<GamePlan?> GetByIdAsync(Guid planId);
    // Null when the explorer has no active plan.
    Task<GamePlan?> GetActiveByExplorerAsync(Guid explorerId);
    Task<List<GamePlan>> GetActiveWithChallengeAsync(Guid challengeId);
    void Add(GamePlan plan);
}
