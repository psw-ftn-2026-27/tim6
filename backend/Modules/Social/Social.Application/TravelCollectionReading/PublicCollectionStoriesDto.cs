namespace Social.Application.TravelCollectionReading;

/// <summary>
/// The stories of a published collection, from oldest to newest, as the viewer sees them.
/// FollowsAuthor is filled by the queries class, which asks the follow read repository.
/// </summary>
public sealed record PublicCollectionStoriesDto(
    Guid AuthorId,
    Guid TourId,
    string TourName,
    bool FollowsAuthor,
    List<PublicCollectionStoryDto> Stories);
