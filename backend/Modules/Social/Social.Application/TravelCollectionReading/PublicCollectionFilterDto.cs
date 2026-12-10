using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollectionReading;

/// <summary>
/// The filter of the public list: the selected tour, or none, and the selected tags, possibly none.
/// Bound from the query string, where a missing tag list means no tags, so the list starts empty.
/// </summary>
public sealed record PublicCollectionFilterDto
{
    public Guid? TourId { get; init; }
    public List<CollectionTag> Tags { get; init; } = [];
}
