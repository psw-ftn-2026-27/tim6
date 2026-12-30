using Games.Application.Challenges;

namespace Games.Application.GroupHuntWaiting;

// MeetingAreaRadiusInMeters is the circle the server checks, so the page draws exactly that circle.
public sealed record WaitingRoomHuntDto(
    Guid Id,
    string Name,
    LocationDto MeetingPoint,
    int MeetingAreaRadiusInMeters,
    string MeetingPointDescription,
    int MinGroupSize,
    int MaxGroupSize);
