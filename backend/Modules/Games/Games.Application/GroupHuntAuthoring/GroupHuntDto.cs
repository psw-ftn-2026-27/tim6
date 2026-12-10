using Games.Application.Challenges;
using Games.Domain.Challenges;

namespace Games.Application.GroupHuntAuthoring;

// Stations are ordered by their number.
public sealed record GroupHuntDto(
    Guid Id,
    string Name,
    string Description,
    LocationDto? MeetingPoint,
    string MeetingPointDescription,
    int MinGroupSize,
    int MaxGroupSize,
    int Xp,
    ChallengeStatus Status,
    DateTime CreatedAt,
    List<StationDto> Stations);
