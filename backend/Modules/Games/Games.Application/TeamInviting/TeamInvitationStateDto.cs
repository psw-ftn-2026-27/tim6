using Games.Domain.TeamInvitations;

namespace Games.Application.TeamInviting;

// The active or the last invitation of the team, null when it was never invited, and why the explorer who
// reads it cannot invite the team or press "Going" now, null when they can.
public sealed record TeamInvitationStateDto(TeamInvitationDto? Invitation, NotFreeReason? ReasonNotFree);
