using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollectionAuthoring;

public sealed record MyCollectionDto(Guid Id, string Name, List<CollectionTag> Tags, CollectionStatus Status);
