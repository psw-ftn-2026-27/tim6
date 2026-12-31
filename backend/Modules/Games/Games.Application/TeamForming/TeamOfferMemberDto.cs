namespace Games.Application.TeamForming;

// IsFollowed tells whether the signed-in explorer follows the member; it is false for the explorer
// themselves (P7). HasAccepted tells whether the member pressed "Stay a team".
public sealed record TeamOfferMemberDto(Guid Id, string Email, bool IsFollowed, bool HasAccepted);
