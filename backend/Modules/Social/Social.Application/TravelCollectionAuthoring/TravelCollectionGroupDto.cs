namespace Social.Application.TravelCollectionAuthoring;

/// <summary>
/// The author's highlights about one tour. <see cref="Collection"/> is null while the group is unpublished.
/// </summary>
public sealed record TravelCollectionGroupDto(
    Guid TourId,
    string TourName,
    string CoverImage,
    int StoryCount,
    MyCollectionDto? Collection);
