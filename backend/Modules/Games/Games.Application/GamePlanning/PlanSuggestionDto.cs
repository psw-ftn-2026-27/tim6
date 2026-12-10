using Games.Domain.GamePlanning;

namespace Games.Application.GamePlanning;

public sealed record PlanSuggestionDto(
    List<PlannedChallengeDto> Challenges,
    int WalkingMinutes,
    int ChallengeMinutes,
    PlanOutcome Outcome);
