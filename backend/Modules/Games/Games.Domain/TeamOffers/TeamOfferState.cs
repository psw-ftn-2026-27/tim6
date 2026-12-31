namespace Games.Domain.TeamOffers;

// What one member of the run sees of the offer.
public enum TeamOfferState
{
    CanAccept,
    Waiting,
    TeamFormed,
    // The explorer accepted, but is not in the team that formed: they left it or were left out of it.
    NotInFormedTeam,
    AlreadyTogether,
    NobodyElseAccepted,
    HasFiveTeams,
    TeamNoLongerExists,
    Expired
}
