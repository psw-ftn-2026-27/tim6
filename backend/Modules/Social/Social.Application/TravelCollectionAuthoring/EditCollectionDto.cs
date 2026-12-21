using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollectionAuthoring;

public sealed record EditCollectionDto(string Name, List<CollectionTag> Tags);
