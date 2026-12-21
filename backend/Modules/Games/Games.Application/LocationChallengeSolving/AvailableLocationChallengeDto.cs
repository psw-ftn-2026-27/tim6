using Games.Application.Challenges;

namespace Games.Application.LocationChallengeSolving;

// A challenge is not started, in progress (HasAttemptInProgress) or solved (IsSolved).
// FoundHiddenPointCount is how many of its HiddenPointCount hidden points the explorer has found.
public sealed record AvailableLocationChallengeDto(
    Guid Id,
    string Name,
    LocationDto Location,
    int Xp,
    bool HasAttemptInProgress,
    bool IsSolved,
    int FoundHiddenPointCount,
    int HiddenPointCount);
