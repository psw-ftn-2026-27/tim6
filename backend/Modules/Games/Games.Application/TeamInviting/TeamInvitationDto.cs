using Games.Domain.TeamInvitations;

namespace Games.Application.TeamInviting;

// IsInvited and IsInRun are about the explorer who reads it; RunId only once the invitation set off.
// HuntExists is false once an administrator deleted the hunt, and HuntName is then empty.
public sealed record TeamInvitationDto(
    Guid Id,
    Guid HuntId,
    string HuntName,
    bool HuntExists,
    bool HuntAcceptsPlayers,
    TeamInvitationStatus Status,
    int SecondsLeft,
    Guid? RunId,
    bool IsInvited,
    bool IsInRun,
    List<InvitationResponseDto> Responses);
