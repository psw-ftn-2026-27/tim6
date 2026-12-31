using Games.Application.Challenges;

namespace Games.Application.ChallengeMap;

public sealed record GroupHuntOnMapDto(
    Guid Id,
    string Name,
    string Description,
    string MeetingPointDescription,
    int MinGroupSize,
    int MaxGroupSize,
    int Xp,
    LocationDto MeetingPoint,
    bool IsSolved);
