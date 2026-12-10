using Shared.Domain.Exceptions;
using Social.Application.Stories;
using Social.Application.TravelCollections;
using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollectionAuthoring;

public sealed class TravelCollectionAuthoringService
{
    private readonly ITravelCollectionRepository _collectionRepository;
    private readonly IStoryRepository _storyRepository;
    private readonly TravelCollectionLifecycle _lifecycle;
    private readonly IUnitOfWork _unitOfWork;

    public TravelCollectionAuthoringService(
        ITravelCollectionRepository collectionRepository,
        IStoryRepository storyRepository,
        TravelCollectionLifecycle lifecycle,
        IUnitOfWork unitOfWork)
    {
        _collectionRepository = collectionRepository;
        _storyRepository = storyRepository;
        _lifecycle = lifecycle;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> PublishCollectionAsync(Guid authorId, PublishCollectionDto dto)
    {
        var highlightsOfTour = await _storyRepository.GetHighlightsOfTourAsync(authorId, dto.TourId);
        var existingCollection = await _collectionRepository.GetByAuthorAndTourAsync(authorId, dto.TourId);

        var content = new CollectionContent(dto.Name, dto.Tags);

        var collection = _lifecycle.Publish(authorId, dto.TourId, content, highlightsOfTour, existingCollection);
        _collectionRepository.Add(collection);
        await _unitOfWork.SaveChangesAsync();

        return collection.Id;
    }

    public async Task EditCollectionAsync(Guid collectionId, Guid userId, EditCollectionDto dto)
    {
        var collection = await GetCollectionAsync(collectionId);

        collection.Edit(userId, new CollectionContent(dto.Name, dto.Tags));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UnpublishCollectionAsync(Guid collectionId, Guid userId)
    {
        var collection = await GetCollectionAsync(collectionId);

        collection.Unpublish(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RepublishCollectionAsync(Guid collectionId, Guid userId)
    {
        var collection = await GetCollectionAsync(collectionId);

        collection.Republish(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<TravelCollection> GetCollectionAsync(Guid collectionId)
    {
        return await _collectionRepository.GetByIdAsync(collectionId)
            ?? throw new NotFoundException($"Travel collection {collectionId} does not exist.");
    }
}
