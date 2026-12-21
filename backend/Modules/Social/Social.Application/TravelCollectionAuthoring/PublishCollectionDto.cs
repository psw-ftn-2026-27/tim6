using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollectionAuthoring;

public sealed record PublishCollectionDto(Guid TourId, string Name, List<CollectionTag> Tags);
