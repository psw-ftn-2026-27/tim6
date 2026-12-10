using Shared.Domain.Exceptions;
using Social.Application.Stories;
using Social.Application.TravelCollections;
using Social.Domain.Stories;

namespace Social.Application.StoryHighlighting;

public sealed class StoryHighlightingService
{
    private readonly IStoryRepository _storyRepository;
    private readonly TravelCollectionDissolver _collectionDissolver;
    private readonly IUnitOfWork _unitOfWork;

    public StoryHighlightingService(
        IStoryRepository storyRepository,
        TravelCollectionDissolver collectionDissolver,
        IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _collectionDissolver = collectionDissolver;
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
        await _collectionDissolver.DissolveIfLastHighlightAsync(story);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }
}
