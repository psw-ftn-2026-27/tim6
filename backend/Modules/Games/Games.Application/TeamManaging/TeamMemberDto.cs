namespace Games.Application.TeamManaging;

// IsFollowed tells whether the signed-in explorer follows the member; it is false for the explorer
// themselves (P7).
public sealed record TeamMemberDto(Guid Id, string Email, bool IsFollowed);
