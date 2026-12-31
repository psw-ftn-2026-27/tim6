using Games.Domain.TeamInvitations;

namespace Games.Application.TeamInviting;

// IsInvited and IsInRun are about the explorer who reads it; RunId only once the invitation set off.
public sealed record TeamInvitationDto(
    Guid Id,
    Guid HuntId,
    string HuntName,
    bool HuntAcceptsPlayers,
    TeamInvitationStatus Status,
    int SecondsLeft,
    Guid? RunId,
    bool IsInvited,
    bool IsInRun,
    List<InvitationResponseDto> Responses);
