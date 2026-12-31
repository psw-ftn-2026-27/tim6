using Games.Application.Stories;
using Games.Domain.Stories;
using Shared.Domain.Exceptions;

namespace Games.Application.StoryPublishing;

public sealed class StoryPublishingService
{
    private readonly IStoryRepository _storyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StoryPublishingService(IStoryRepository storyRepository, IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _unitOfWork = unitOfWork;
    }

    // Publishing again after retiring is the same command; the story keeps its first publishing time.
    public async Task PublishAsync(Guid storyId)
    {
        var story = await GetStoryAsync(storyId);

        story.Publish(DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RetireAsync(Guid storyId)
    {
        var story = await GetStoryAsync(storyId);

        story.Retire();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task ArchiveAsync(Guid storyId)
    {
        var story = await GetStoryAsync(storyId);

        story.Archive();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }
}
