namespace Games.Application.TeamInviting;

// Only the ID of the explorer; the team page takes their email from the members of the team.
public sealed record InvitationResponseDto(Guid TouristId, bool IsGoing);
