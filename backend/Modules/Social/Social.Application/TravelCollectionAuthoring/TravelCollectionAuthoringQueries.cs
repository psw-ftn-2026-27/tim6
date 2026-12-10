using Social.Application.Stories;
using Social.Application.TravelCollections;

namespace Social.Application.TravelCollectionAuthoring;

public sealed class TravelCollectionAuthoringQueries
{
    private readonly ITravelCollectionReadRepository _collectionReadRepository;
    private readonly IStoryReadRepository _storyReadRepository;

    public TravelCollectionAuthoringQueries(
        ITravelCollectionReadRepository collectionReadRepository,
        IStoryReadRepository storyReadRepository)
    {
        _collectionReadRepository = collectionReadRepository;
        _storyReadRepository = storyReadRepository;
    }

    public Task<List<TravelCollectionGroupDto>> GetMyCollectionsAsync(Guid authorId)
    {
        return _collectionReadRepository.GetGroupsByAuthorAsync(authorId);
    }

    public Task<List<CollectionStoryDto>> GetCollectionStoriesAsync(Guid authorId, Guid tourId)
    {
        return _storyReadRepository.GetHighlightsOfTourByAuthorAsync(authorId, tourId);
    }
}
