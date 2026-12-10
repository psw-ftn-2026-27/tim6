using Shared.Domain.Exceptions;
using Social.Application.Stories;
using Social.Application.TravelCollections;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;

namespace Social.Application.StoryHighlighting;

public sealed class StoryHighlightingService
{
    private readonly IStoryRepository _storyRepository;
    private readonly ITravelCollectionRepository _collectionRepository;
    private readonly TravelCollectionLifecycle _collectionLifecycle;
    private readonly IUnitOfWork _unitOfWork;

    public StoryHighlightingService(
        IStoryRepository storyRepository,
        ITravelCollectionRepository collectionRepository,
        TravelCollectionLifecycle collectionLifecycle,
        IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _collectionRepository = collectionRepository;
        _collectionLifecycle = collectionLifecycle;
        _unitOfWork = unitOfWork;
    }

    public async Task MarkAsHighlightAsync(Guid storyId, Guid userId)
    {
        var story = await GetStoryAsync(storyId);

        story.MarkAsHighlight(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveHighlightAsync(Guid storyId, Guid userId)
    {
        var story = await GetStoryAsync(storyId);

        story.RemoveHighlight(userId);
        await RemoveCollectionLeftWithoutHighlightsAsync(story);
        await _unitOfWork.SaveChangesAsync();
    }

    // A collection disappears together with the last highlight of its tour (P8).
    private async Task RemoveCollectionLeftWithoutHighlightsAsync(Story story)
    {
        var collection = await _collectionRepository.GetByAuthorAndTourAsync(story.AuthorId, story.Reference.ReferenceId);
        if (collection is null)
        {
            return;
        }

        var remainingHighlights = await _storyRepository.GetOtherHighlightsOfTourAsync(
            story.AuthorId, story.Reference.ReferenceId, story.Id);
        if (_collectionLifecycle.ShouldDissolve(collection, remainingHighlights))
        {
            _collectionRepository.Remove(collection);
        }
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }
}
