namespace Social.Domain.DismissedRecommendations;

/// <summary>
/// A tour a user completed, as <see cref="CompanionRecommender"/> sees it: its ID and its tags.
/// </summary>
public sealed record CompletedTour(Guid TourId, List<Tag> Tags);
