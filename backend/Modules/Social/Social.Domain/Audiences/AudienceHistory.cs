namespace Social.Domain.Audiences;

/// <summary>
/// Everything the offers of one tourist are derived from. The completed tours, memberships and
/// declined offers are all those of the given tourist.
/// </summary>
public sealed record AudienceHistory(
    Guid TouristId,
    List<CompletedTour> CompletedTours,
    List<AudienceMembership> Memberships,
    List<DeclinedAudienceOffer> DeclinedOffers);
