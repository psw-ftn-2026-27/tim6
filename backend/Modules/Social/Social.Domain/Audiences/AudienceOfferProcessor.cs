using Shared.Domain.Exceptions;

namespace Social.Domain.Audiences;

/// <summary>
/// Derives the offers a tourist can still answer. The completed tours, memberships and declined offers
/// passed to each method are all those of the given tourist.
/// </summary>
public sealed class AudienceOfferProcessor
{
    public List<AudienceOffer> OpenOffers(
        Guid touristId,
        List<CompletedTour> completedTours,
        List<AudienceMembership> memberships,
        List<DeclinedAudienceOffer> declinedOffers)
    {
        return completedTours
            .Where(tour => tour.AuthorId != touristId)
            .GroupBy(tour => tour.AuthorId)
            .Select(authorTours => authorTours.MaxBy(tour => tour.CompletedAt)!)
            .Where(tour => !IsActiveMember(tour.AuthorId, memberships)
                && !IsDeclined(tour, declinedOffers)
                && !IsClosedByLeaving(tour, memberships))
            .Select(tour => new AudienceOffer(touristId, tour.AuthorId, tour.TourId, tour.CompletedAt))
            .ToList();
    }

    public AudienceMembership Join(
        Guid touristId,
        Guid authorId,
        List<CompletedTour> completedTours,
        List<AudienceMembership> memberships,
        List<DeclinedAudienceOffer> declinedOffers)
    {
        var offer = GetOpenOffer(touristId, authorId, completedTours, memberships, declinedOffers);
        return new AudienceMembership(offer.TouristId, offer.AuthorId, offer.TourId);
    }

    public DeclinedAudienceOffer Decline(
        Guid touristId,
        Guid authorId,
        List<CompletedTour> completedTours,
        List<AudienceMembership> memberships,
        List<DeclinedAudienceOffer> declinedOffers)
    {
        var offer = GetOpenOffer(touristId, authorId, completedTours, memberships, declinedOffers);
        return new DeclinedAudienceOffer(offer.TouristId, offer.AuthorId, offer.TourCompletedAt);
    }

    private AudienceOffer GetOpenOffer(
        Guid touristId,
        Guid authorId,
        List<CompletedTour> completedTours,
        List<AudienceMembership> memberships,
        List<DeclinedAudienceOffer> declinedOffers)
    {
        return OpenOffers(touristId, completedTours, memberships, declinedOffers)
            .FirstOrDefault(offer => offer.AuthorId == authorId)
            ?? throw new DomainException("This offer is no longer available.");
    }

    private static bool IsActiveMember(Guid authorId, List<AudienceMembership> memberships)
    {
        return memberships.Any(membership => membership.AuthorId == authorId && membership.LeftAt is null);
    }

    private static bool IsDeclined(CompletedTour tour, List<DeclinedAudienceOffer> declinedOffers)
    {
        return declinedOffers.Any(declined =>
            declined.AuthorId == tour.AuthorId && declined.TourCompletedAt >= tour.CompletedAt);
    }

    private static bool IsClosedByLeaving(CompletedTour tour, List<AudienceMembership> memberships)
    {
        return memberships.Any(membership =>
            membership.AuthorId == tour.AuthorId && membership.LeftAt >= tour.CompletedAt);
    }
}
