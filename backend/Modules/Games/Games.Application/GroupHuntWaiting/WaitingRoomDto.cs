namespace Games.Application.GroupHuntWaiting;

// FormationDeadline is null while no deadline runs; FormedGroup is null unless the explorer is a
// member of a group formed for the hunt.
public sealed record WaitingRoomDto(
    WaitingRoomHuntDto Hunt,
    int WaitingCount,
    bool IsWaiting,
    DateTime? FormationDeadline,
    FormedGroupDto? FormedGroup);
