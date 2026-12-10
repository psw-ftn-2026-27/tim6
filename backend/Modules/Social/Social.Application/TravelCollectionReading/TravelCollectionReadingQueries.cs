using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;
using Social.Application.TravelCollections;

namespace Social.Application.TravelCollectionReading;

public sealed class TravelCollectionReadingQueries
{
    private readonly ITravelCollectionReadRepository _collectionReadRepository;
    private readonly IIdentityApi _identityApi;

    public TravelCollectionReadingQueries(
        ITravelCollectionReadRepository collectionReadRepository,
        IIdentityApi identityApi)
    {
        _collectionReadRepository = collectionReadRepository;
        _identityApi = identityApi;
    }

    public async Task<PageResult<PublicCollectionDto>> GetPublicCollectionsAsync(
        PublicCollectionFilterDto filter, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var collections = await _collectionReadRepository.GetPublishedAsync(filter.TourId, filter.Tags, page, pageSize);
        var users = await _identityApi.GetUsersByIdsAsync(collections.Items.Select(collection => collection.AuthorId));

        var items = collections.Items
            .Select(collection => collection with
            {
                AuthorEmail = users.TryGetValue(collection.AuthorId, out var author) ? author.Email : null
            })
            .ToList();
        return new PageResult<PublicCollectionDto>(items, collections.TotalCount);
    }

    public Task<List<CollectionTourDto>> GetAvailableToursAsync()
    {
        return _collectionReadRepository.GetToursOfPublishedAsync();
    }

    public async Task<PublicCollectionStoriesDto> GetPublicCollectionStoriesAsync(Guid viewerId, Guid collectionId)
    {
        return await _collectionReadRepository.GetPublishedStoriesAsync(viewerId, collectionId)
            ?? throw new NotFoundException($"Travel collection {collectionId} does not exist.");
    }
}
