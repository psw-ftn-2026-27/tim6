namespace Games.Domain.TeamOffers;

// What one member of the run sees of the offer.
public enum TeamOfferState
{
    CanAccept,
    Waiting,
    TeamFormed,
    AlreadyTogether,
    NobodyElseAccepted,
    HasFiveTeams,
    TeamNoLongerExists,
    Expired
}
