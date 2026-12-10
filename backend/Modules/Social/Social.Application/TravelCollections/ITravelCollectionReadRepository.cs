using Shared.Domain;
using Social.Application.TravelCollectionAuthoring;
using Social.Application.TravelCollectionReading;

namespace Social.Application.TravelCollections;

public interface ITravelCollectionReadRepository
{
    Task<List<TravelCollectionGroupDto>> GetGroupsByAuthorAsync(Guid authorId);
    Task<PageResult<PublicCollectionDto>> GetPublishedAsync(PublicCollectionFilterDto filter, int page, int pageSize);
    Task<List<CollectionTourDto>> GetToursOfPublishedAsync();
    Task<PublicCollectionStoriesDto?> GetPublishedStoriesAsync(Guid viewerId, Guid collectionId);
}
