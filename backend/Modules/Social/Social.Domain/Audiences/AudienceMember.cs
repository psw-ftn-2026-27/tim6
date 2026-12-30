namespace Social.Domain.Audiences;

/// <summary>
/// An active member of an author's audience. The completed tours are only that author's, each tour once.
/// </summary>
public sealed record AudienceMember(
    Guid TouristId,
    DateTime JoinedAt,
    AudienceCircle Circle,
    List<CompletedTour> CompletedTours);
