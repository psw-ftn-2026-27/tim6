namespace Social.Domain.Audiences;

/// <summary>
/// One tour a tourist completed, with its author and the time of the completion.
/// </summary>
public sealed record CompletedTour(Guid TouristId, Guid TourId, string TourName, Guid AuthorId, DateTime CompletedAt);
