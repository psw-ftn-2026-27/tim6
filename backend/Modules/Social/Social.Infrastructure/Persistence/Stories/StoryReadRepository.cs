using Microsoft.EntityFrameworkCore;
using Social.Application.Stories;
using Social.Application.StoryAuthoring;
using Social.Application.StoryViewing;

namespace Social.Infrastructure.Persistence.Stories;

internal sealed class StoryReadRepository : IStoryReadRepository
{
    private readonly SocialDbContext _dbContext;

    public StoryReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<MyStoryDto>> GetByAuthorAsync(Guid authorId, DateTime activeSince)
    {
        return _dbContext.Stories
            .Where(story => story.AuthorId == authorId)
            .OrderByDescending(story => story.PublishedAt)
            .Select(story => new MyStoryDto(
                story.Id,
                story.Image,
                story.Reference.Type,
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.PublishedAt,
                story.PublishedAt > activeSince,
                story.IsHighlight))
            .ToListAsync();
    }

    public async Task<List<FollowedStoryAuthorDto>> GetFollowedAuthorsWithActiveStoriesAsync(
        Guid followerId, DateTime activeSince)
    {
        var activeStories = await _dbContext.Stories
            .Where(story => story.PublishedAt > activeSince
                && _dbContext.Follows.Any(follow =>
                    follow.FollowerId == followerId && follow.FollowedUserId == story.AuthorId))
            .Select(story => new
            {
                story.AuthorId,
                story.PublishedAt,
                story.Image,
                IsViewed = story.Views.Any(view => view.ViewerId == followerId)
            })
            .ToListAsync();

        // Users with an unviewed story come first (P2); within each part the newest story comes first.
        return activeStories
            .GroupBy(story => story.AuthorId)
            .Select(stories => new FollowedStoryAuthorDto(
                stories.Key,
                null,
                stories.Any(story => !story.IsViewed),
                stories.Max(story => story.PublishedAt),
                stories.MaxBy(story => story.PublishedAt)!.Image))
            .OrderByDescending(author => author.HasUnviewedStories)
            .ThenByDescending(author => author.LatestStoryPublishedAt)
            .ToList();
    }

    public Task<List<StoryDto>> GetActiveByAuthorForFollowerAsync(Guid viewerId, Guid authorId, DateTime activeSince)
    {
        return _dbContext.Stories
            .Where(story => story.AuthorId == authorId
                && story.PublishedAt > activeSince
                && _dbContext.Follows.Any(follow =>
                    follow.FollowerId == viewerId && follow.FollowedUserId == authorId))
            .OrderBy(story => story.PublishedAt)
            .Select(story => new StoryDto(
                story.Id,
                story.AuthorId,
                null,
                story.Image,
                story.Reference.Type,
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.PublishedAt,
                story.Views.Any(view => view.ViewerId == viewerId),
                story.Likes.Any(like => like.UserId == viewerId)))
            .ToListAsync();
    }

    public Task<List<StoryDto>> GetHighlightsByAuthorForAuthorOrFollowerAsync(Guid viewerId, Guid authorId)
    {
        return _dbContext.Stories
            .Where(story => story.AuthorId == authorId
                && story.IsHighlight
                && (viewerId == authorId || _dbContext.Follows.Any(follow =>
                    follow.FollowerId == viewerId && follow.FollowedUserId == authorId)))
            .OrderBy(story => story.PublishedAt)
            .Select(story => new StoryDto(
                story.Id,
                story.AuthorId,
                null,
                story.Image,
                story.Reference.Type,
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.PublishedAt,
                story.Views.Any(view => view.ViewerId == viewerId),
                story.Likes.Any(like => like.UserId == viewerId)))
            .ToListAsync();
    }
}
