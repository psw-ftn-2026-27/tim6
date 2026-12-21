using Games.Application.Challenges;

namespace Games.Application.GroupHuntAuthoring;

// The basic data of a hunt, the same when it is created and when it is edited.
public sealed record GroupHuntDetailsDto(
    string Name,
    string Description,
    LocationDto MeetingPoint,
    string MeetingPointDescription,
    int MinGroupSize,
    int MaxGroupSize,
    int Xp);
