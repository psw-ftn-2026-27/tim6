using Games.Domain.GroupHuntRuns;
using Games.Domain.HuntWaitingRooms;

namespace Games.Domain.TeamInvitations;

// What may keep one or more explorers from going on a hunt with their team: their runs in progress, the
// waiting rooms they are in and the active invitations they are in. TeamInviter decides from these for
// one explorer at a time, so the collections may hold those of several explorers.
public sealed record PlayerCommitments(
    IReadOnlyCollection<GroupHuntRun> Runs,
    IReadOnlyCollection<HuntWaitingRoom> Rooms,
    IReadOnlyCollection<TeamInvitation> Invitations);
