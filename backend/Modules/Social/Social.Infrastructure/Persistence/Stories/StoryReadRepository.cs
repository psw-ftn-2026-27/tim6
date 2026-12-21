using Microsoft.EntityFrameworkCore;
using Neo4j.Driver;
using Social.Application.Stories;
using Social.Application.StoryAuthoring;
using Social.Application.StoryViewing;
using Social.Application.TravelCollectionAuthoring;
using Social.Domain.Stories;

namespace Social.Infrastructure.Persistence.Stories;

internal sealed class StoryReadRepository : IStoryReadRepository
{
    private readonly SocialDbContext _dbContext;
    private readonly IDriver _graph;

    public StoryReadRepository(SocialDbContext dbContext, IDriver graph)
    {
        _dbContext = dbContext;
        _graph = graph;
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
                story.IsHighlight,
                story.Views.Count,
                story.Likes.Count))
            .ToListAsync();
    }

    public async Task<StoryInsightsDto?> GetInsightsForAuthorAsync(Guid authorId, Guid storyId)
    {
        var story = await _dbContext.Stories
            .Where(story => story.Id == storyId && story.AuthorId == authorId)
            .Select(story => new
            {
                story.Image,
                Views = story.Views.Select(view => new StoryView(view.ViewerId, view.ViewedAt)).ToList(),
                Likes = story.Likes.Select(like => new StoryLike(like.UserId, like.LikedAt)).ToList()
            })
            .SingleOrDefaultAsync();
        if (story is null)
        {
            return null;
        }

        return new StoryInsightsDto(
            story.Image, story.Views.Count, story.Likes.Count, OrderInsightUsers(story.Views, story.Likes));
    }

    // Users who liked come first, by like time; then the other viewers, by view time; newest first in both.
    private static List<StoryInsightUserDto> OrderInsightUsers(List<StoryView> views, List<StoryLike> likes)
    {
        var likers = likes
            .OrderByDescending(like => like.LikedAt)
            .Select(like => new StoryInsightUserDto(like.UserId, null, true));
        var otherViewers = views
            .Where(view => likes.All(like => like.UserId != view.ViewerId))
            .OrderByDescending(view => view.ViewedAt)
            .Select(view => new StoryInsightUserDto(view.ViewerId, null, false));

        return likers.Concat(otherViewers).ToList();
    }

    public async Task<List<FollowedStoryAuthorDto>> GetFollowedAuthorsWithActiveStoriesAsync(
        Guid followerId, DateTime activeSince)
    {
        var followedUserIds = await GetFollowedUserIdsAsync(followerId);
        var activeStories = await _dbContext.Stories
            .Where(story => story.PublishedAt > activeSince && followedUserIds.Contains(story.AuthorId))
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

    public async Task<List<StoryDto>> GetActiveByAuthorForFollowerAsync(Guid viewerId, Guid authorId, DateTime activeSince)
    {
        if (!await FollowsAsync(viewerId, authorId))
        {
            return [];
        }

        var stories = _dbContext.Stories
            .Where(story => story.AuthorId == authorId && story.PublishedAt > activeSince)
            .OrderBy(story => story.PublishedAt);

        return await ToStoryDtosAsync(stories, viewerId);
    }

    public async Task<List<StoryDto>> GetHighlightsByAuthorForAuthorOrFollowerAsync(Guid viewerId, Guid authorId)
    {
        if (viewerId != authorId && !await FollowsAsync(viewerId, authorId))
        {
            return [];
        }

        var stories = _dbContext.Stories
            .Where(story => story.AuthorId == authorId && story.IsHighlight)
            .OrderBy(story => story.PublishedAt);

        return await ToStoryDtosAsync(stories, viewerId);
    }

    // Follows live in the graph and stories in PostgreSQL, so the follows are read first
    // and the stories are filtered by them.
    private async Task<List<Guid>> GetFollowedUserIdsAsync(Guid followerId)
    {
        var result = await _graph.ExecutableQuery("""
                MATCH (:User {id: $followerId})-[:FOLLOWS]->(followed:User)
                RETURN followed.id AS id
                """)
            .WithParameters(new { followerId = followerId.ToString() })
            .ExecuteAsync();

        return result.Result.Select(record => Guid.Parse((string)record["id"])).ToList();
    }

    private async Task<bool> FollowsAsync(Guid followerId, Guid followedUserId)
    {
        var result = await _graph.ExecutableQuery("""
                MATCH (:User {id: $followerId})-[follows:FOLLOWS]->(:User {id: $followedUserId})
                RETURN count(follows) > 0 AS follows
                """)
            .WithParameters(new { followerId = followerId.ToString(), followedUserId = followedUserId.ToString() })
            .ExecuteAsync();

        return (bool)result.Result[0]["follows"];
    }

    public Task<List<CollectionStoryDto>> GetHighlightsOfTourByAuthorAsync(Guid authorId, Guid tourId)
    {
        return _dbContext.Stories
            .Where(story => story.AuthorId == authorId
                && story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour
                && story.Reference.ReferenceId == tourId)
            .OrderBy(story => story.PublishedAt)
            .Select(story => new CollectionStoryDto(story.Id, story.Image, story.PublishedAt))
            .ToListAsync();
    }

    // Shared by the active stories and the highlights: IsViewed and IsLiked are computed for the viewer.
    private static Task<List<StoryDto>> ToStoryDtosAsync(IQueryable<Story> stories, Guid viewerId)
    {
        return stories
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
