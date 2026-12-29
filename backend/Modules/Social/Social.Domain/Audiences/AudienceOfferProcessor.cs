using Shared.Domain.Exceptions;

namespace Social.Domain.Audiences;

/// <summary>
/// Derives the offers a tourist can still answer.
/// </summary>
public sealed class AudienceOfferProcessor
{
    public List<AudienceOffer> OpenOffers(AudienceHistory history)
    {
        return history.CompletedTours
            .Where(tour => tour.AuthorId != history.TouristId)
            .GroupBy(tour => tour.AuthorId)
            .Select(authorTours => authorTours.MaxBy(tour => tour.CompletedAt)!)
            .Where(tour => !IsActiveMember(tour.AuthorId, history.Memberships)
                && !IsDeclined(tour, history.DeclinedOffers)
                && !IsClosedByLeaving(tour, history.Memberships))
            .Select(tour => new AudienceOffer(history.TouristId, tour.AuthorId, tour.TourId, tour.CompletedAt))
            .ToList();
    }

    public AudienceMembership Join(AudienceHistory history, Guid authorId)
    {
        var offer = GetOpenOffer(history, authorId);
        return new AudienceMembership(offer.TouristId, offer.AuthorId, offer.TourId);
    }

    public DeclinedAudienceOffer Decline(AudienceHistory history, Guid authorId)
    {
        var offer = GetOpenOffer(history, authorId);
        return new DeclinedAudienceOffer(offer.TouristId, offer.AuthorId, offer.TourCompletedAt);
    }

    private AudienceOffer GetOpenOffer(AudienceHistory history, Guid authorId)
    {
        return OpenOffers(history)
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
