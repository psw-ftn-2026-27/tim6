using Shared.Domain.Exceptions;
using Social.Application.Following;
using Social.Application.Stories;
using Social.Domain.Stories;

namespace Social.Application.StoryViewing;

public sealed class StoryViewingService
{
    private readonly IStoryRepository _storyRepository;
    private readonly IFollowRepository _followRepository;
    private readonly StoryLikeProcessor _likeProcessor;
    private readonly IUnitOfWork _unitOfWork;

    public StoryViewingService(
        IStoryRepository storyRepository,
        IFollowRepository followRepository,
        StoryLikeProcessor likeProcessor,
        IUnitOfWork unitOfWork)
    {
        _storyRepository = storyRepository;
        _followRepository = followRepository;
        _likeProcessor = likeProcessor;
        _unitOfWork = unitOfWork;
    }

    public async Task RecordViewAsync(Guid storyId, Guid userId)
    {
        var story = await GetStoryAsync(storyId);

        story.RecordView(userId, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task LikeStoryAsync(Guid storyId, Guid userId)
    {
        var story = await GetStoryAsync(storyId);
        var followOfAuthor = await _followRepository.GetAsync(userId, story.AuthorId);

        _likeProcessor.Like(story, userId, followOfAuthor, DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveLikeAsync(Guid storyId, Guid userId)
    {
        var story = await GetStoryAsync(storyId);

        story.RemoveLike(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Story> GetStoryAsync(Guid storyId)
    {
        return await _storyRepository.GetByIdAsync(storyId)
            ?? throw new NotFoundException($"Story {storyId} does not exist.");
    }
}
