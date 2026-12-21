using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollectionReading;

/// <summary>
/// A published collection on the public list. The tour name, the cover image (the image of the oldest
/// story) and the story count come from the author's highlights of the tour.
/// </summary>
public sealed record PublicCollectionDto(
    Guid Id,
    string Name,
    Guid AuthorId,
    string? AuthorEmail,
    string TourName,
    List<CollectionTag> Tags,
    string CoverImage,
    int StoryCount);
