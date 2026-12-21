using Games.Domain.Challenges;

namespace Games.Domain.GamePlanning;

// A published challenge with a theme and a duration, as much of it as planning needs, with whether
// the explorer has solved it.
public sealed record PlanCandidate(
    Guid ChallengeId,
    string Name,
    Location Location,
    ChallengeTheme Theme,
    int DurationInMinutes,
    bool IsSolved);
