using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;

namespace Games.Application.LocationChallengeSolving;

// EarnedXp and XpAward come from the explorer's progress on the challenge; they are null until the attempt
// is completed, and XpAward also for an attempt completed before levels were introduced. PlanBonus is
// null unless completing this challenge completed one of the explorer's plans.
public sealed record LocationChallengeAttemptDto(
    Guid Id,
    string Name,
    LocationDto Center,
    double RadiusInMeters,
    List<AttemptHiddenPointDto> HiddenPoints,
    DateTime? CompletedAt,
    int? EarnedXp,
    XpAwardDto? XpAward,
    XpAwardDto? PlanBonus);
