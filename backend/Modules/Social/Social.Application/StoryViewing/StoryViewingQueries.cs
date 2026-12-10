using Identity.Contracts;
using Social.Application.Stories;
using Social.Domain.Stories;

namespace Social.Application.StoryViewing;

public sealed class StoryViewingQueries
{
    private readonly IStoryReadRepository _storyReadRepository;
    private readonly IIdentityApi _identityApi;

    public StoryViewingQueries(IStoryReadRepository storyReadRepository, IIdentityApi identityApi)
    {
        _storyReadRepository = storyReadRepository;
        _identityApi = identityApi;
    }

    public async Task<List<FollowedStoryAuthorDto>> GetFollowedStoriesAsync(Guid followerId)
    {
        var authors = await _storyReadRepository.GetFollowedAuthorsWithActiveStoriesAsync(
            followerId, DateTime.UtcNow - Story.ActiveDuration);
        var users = await _identityApi.GetUsersByIdsAsync(authors.Select(author => author.UserId));
        return authors.Select(author => author with
        {
            Email = users.TryGetValue(author.UserId, out var user) ? user.Email : null
        }).ToList();
    }

    public async Task<List<StoryDto>> GetUserStoriesAsync(Guid viewerId, Guid authorId)
    {
        var stories = await _storyReadRepository.GetActiveByAuthorForFollowerAsync(
            viewerId, authorId, DateTime.UtcNow - Story.ActiveDuration);
        return await WithAuthorEmailAsync(stories, authorId);
    }

    public async Task<List<StoryDto>> GetUserHighlightsAsync(Guid viewerId, Guid authorId)
    {
        var highlights = await _storyReadRepository.GetHighlightsByAuthorForAuthorOrFollowerAsync(viewerId, authorId);
        return await WithAuthorEmailAsync(highlights, authorId);
    }

    private async Task<List<StoryDto>> WithAuthorEmailAsync(List<StoryDto> stories, Guid authorId)
    {
        if (stories.Count == 0)
        {
            return stories;
        }

        var users = await _identityApi.GetUsersByIdsAsync([authorId]);
        var email = users.TryGetValue(authorId, out var user) ? user.Email : null;
        return stories.Select(story => story with { AuthorEmail = email }).ToList();
    }
}
