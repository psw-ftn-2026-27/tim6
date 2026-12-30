namespace Social.Domain.Audiences;

/// <summary>
/// A tour that is published at the moment of the announcement, with its author.
/// </summary>
public sealed record PublishedTour(Guid TourId, Guid AuthorId);
