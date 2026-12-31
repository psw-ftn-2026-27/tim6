using Games.Domain.TeamOffers;

namespace Games.Application.TeamForming;

// What a member of a successful run sees of the offer "Stay a team". SecondsLeft is 0 once the window
// has closed. TeamId and TeamName are set only when the team formed and the member is in it.
public sealed record TeamOfferDto(
    Guid RunId,
    TeamOfferState State,
    int SecondsLeft,
    Guid? TeamId,
    string? TeamName,
    List<TeamOfferMemberDto> Members);
