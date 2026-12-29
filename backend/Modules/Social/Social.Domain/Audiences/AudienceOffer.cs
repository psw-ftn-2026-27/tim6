namespace Social.Domain.Audiences;

/// <summary>
/// An open offer to join an author's audience. It is derived from one completed tour and never stored.
/// </summary>
public sealed record AudienceOffer(Guid TouristId, Guid AuthorId, Guid TourId, DateTime TourCompletedAt);
