using Games.Application.ExplorerExperiences;
using Games.Application.GamePlanning;
using Shared.Domain;

namespace Games.Application.GamePlans;

public interface IGamePlanReadRepository
{
    // One page of the explorer's ended plans, the newest first.
    Task<PageResult<EndedPlanDto>> GetEndedByExplorerAsync(Guid explorerId, int page, int pageSize);
    // Null when the explorer has no ended plan.
    Task<EndedPlanDto?> GetLastEndedByExplorerAsync(Guid explorerId);
    // Null unless solving this challenge completed one of the explorer's plans.
    Task<RecordedXpAwardDto?> GetBonusCompletedByAsync(Guid explorerId, Guid challengeId);
}
