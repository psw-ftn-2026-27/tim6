namespace Social.Application.TravelCollectionReading;

/// <summary>
/// The stories of a published collection, from oldest to newest, as the viewer sees them.
/// </summary>
public sealed record PublicCollectionStoriesDto(
    Guid TourId,
    string TourName,
    bool FollowsAuthor,
    List<PublicCollectionStoryDto> Stories);
