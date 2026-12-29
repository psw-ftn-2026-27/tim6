using Games.Domain.GamePlans;

namespace Games.Application.GamePlanning;

// How one plan ended. EndedAt is null for a plan abandoned before outcomes were introduced, and
// BonusXp is null unless the plan succeeded.
public sealed record EndedPlanDto(
    Guid Id,
    GamePlanStatus Status,
    DateTime StartedAt,
    DateTime? EndedAt,
    int SolvedCount,
    int TotalCount,
    int? BonusXp);
