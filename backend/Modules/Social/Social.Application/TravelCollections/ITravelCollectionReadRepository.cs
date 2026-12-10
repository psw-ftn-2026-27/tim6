using Shared.Domain;
using Social.Application.TravelCollectionAuthoring;
using Social.Application.TravelCollectionReading;
using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollections;

public interface ITravelCollectionReadRepository
{
    Task<List<TravelCollectionGroupDto>> GetGroupsByAuthorAsync(Guid authorId);
    Task<PageResult<PublicCollectionDto>> GetPublishedAsync(Guid? tourId, List<CollectionTag> tags, int page, int pageSize);
    Task<List<CollectionTourDto>> GetToursOfPublishedAsync();
    Task<PublicCollectionStoriesDto?> GetPublishedStoriesAsync(Guid viewerId, Guid collectionId);
}
