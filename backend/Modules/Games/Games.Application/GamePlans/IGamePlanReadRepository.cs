using Games.Application.ExplorerExperiences;
using Games.Application.GamePlanning;

namespace Games.Application.GamePlans;

public interface IGamePlanReadRepository
{
    // The explorer's ended plans, the newest first.
    Task<List<EndedPlanDto>> GetEndedByExplorerAsync(Guid explorerId);
    // Null when the explorer has no ended plan.
    Task<EndedPlanDto?> GetLastEndedByExplorerAsync(Guid explorerId);
    // Null unless solving this challenge completed one of the explorer's plans.
    Task<RecordedXpAwardDto?> GetBonusCompletedByAsync(Guid explorerId, Guid challengeId);
}
