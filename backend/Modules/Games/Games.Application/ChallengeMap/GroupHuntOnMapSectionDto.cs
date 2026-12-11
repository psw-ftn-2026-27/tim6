namespace Games.Application.ChallengeMap;

// The section under the map for a group hunt: its details and its waiting room, counted by the
// room itself (P9).
public sealed record GroupHuntOnMapSectionDto(
    string Description,
    string MeetingPointDescription,
    int MinGroupSize,
    int MaxGroupSize,
    int WaitingCount,
    bool IsWaiting);
