using Social.Application.StoryAuthoring;
using Social.Application.StoryViewing;

namespace Social.Application.Stories;

public interface IStoryReadRepository
{
    Task<List<MyStoryDto>> GetByAuthorAsync(Guid authorId, DateTime activeSince);
    Task<StoryInsightsDto?> GetInsightsForAuthorAsync(Guid storyId, Guid authorId);
    Task<List<FollowedStoryAuthorDto>> GetFollowedAuthorsWithActiveStoriesAsync(Guid followerId, DateTime activeSince);
    Task<List<StoryDto>> GetActiveByAuthorForFollowerAsync(Guid viewerId, Guid authorId, DateTime activeSince);
    Task<List<StoryDto>> GetHighlightsByAuthorForAuthorOrFollowerAsync(Guid viewerId, Guid authorId);
}
