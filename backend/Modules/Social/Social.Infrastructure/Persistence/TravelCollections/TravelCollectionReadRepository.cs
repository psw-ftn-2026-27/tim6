using Microsoft.EntityFrameworkCore;
using Shared.Domain;
using Social.Application.TravelCollectionAuthoring;
using Social.Application.TravelCollectionReading;
using Social.Application.TravelCollections;
using Social.Domain.Stories;
using Social.Domain.TravelCollections;

namespace Social.Infrastructure.Persistence.TravelCollections;

internal sealed class TravelCollectionReadRepository : ITravelCollectionReadRepository
{
    private readonly SocialDbContext _dbContext;

    public TravelCollectionReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<TravelCollectionGroupDto>> GetGroupsByAuthorAsync(Guid authorId)
    {
        // Groups are derived from the author's tour highlights (P1, P2); only a published group has a stored collection.
        var highlights = await _dbContext.Stories
            .Where(story => story.AuthorId == authorId
                && story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour)
            .Select(story => new TourHighlight(
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.Image,
                story.PublishedAt))
            .ToListAsync();
        var collections = await _dbContext.TravelCollections
            .Where(collection => collection.AuthorId == authorId)
            .Select(collection => new
            {
                collection.TourId,
                Collection = new MyCollectionDto(collection.Id, collection.Name, collection.Tags.ToList(), collection.Status)
            })
            .ToDictionaryAsync(collection => collection.TourId, collection => collection.Collection);

        return ToGroups(highlights, collections);
    }

    // One group per tour. The cover image and the tour name come from the oldest story of the group,
    // and the groups are ordered by tour name.
    private static List<TravelCollectionGroupDto> ToGroups(
        List<TourHighlight> highlights, Dictionary<Guid, MyCollectionDto> collections)
    {
        return highlights
            .GroupBy(highlight => highlight.TourId)
            .Select(group =>
            {
                var oldest = group.MinBy(highlight => highlight.PublishedAt)!;
                return new TravelCollectionGroupDto(
                    group.Key,
                    oldest.TourName,
                    oldest.Image,
                    group.Count(),
                    collections.GetValueOrDefault(group.Key));
            })
            .OrderBy(group => group.TourName)
            .ToList();
    }

    // The part of a tour highlight the groups are built from. A named type, unlike an anonymous
    // one, can be passed to ToGroups.
    private sealed record TourHighlight(Guid TourId, string TourName, string Image, DateTime PublishedAt);

    public async Task<PageResult<PublicCollectionDto>> GetPublishedAsync(
        Guid? tourId, List<CollectionTag> tags, int page, int pageSize)
    {
        // Only published collections, of every author (P1, P2).
        var published = _dbContext.TravelCollections
            .Where(collection => collection.Status == CollectionStatus.Published);
        if (tourId is not null)
        {
            published = published.Where(collection => collection.TourId == tourId);
        }
        // One condition per selected tag, so a collection must have all of them (P3, P4).
        foreach (var tag in tags)
        {
            published = published.Where(collection => collection.Tags.Contains(tag));
        }

        var totalCount = await published.CountAsync();
        var collections = await published
            .OrderBy(collection => collection.Name)
            .ThenBy(collection => collection.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(collection => new PublishedCollection(
                collection.Id, collection.Name, collection.AuthorId, collection.TourId, collection.Tags.ToList()))
            .ToListAsync();

        var authorIds = collections.Select(collection => collection.AuthorId).Distinct().ToList();
        var tourIds = collections.Select(collection => collection.TourId).Distinct().ToList();
        var highlights = await _dbContext.Stories
            .Where(story => story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour
                && authorIds.Contains(story.AuthorId)
                && tourIds.Contains(story.Reference.ReferenceId))
            .Select(story => new AuthorTourHighlight(
                story.AuthorId,
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.Image,
                story.PublishedAt))
            .ToListAsync();

        return new PageResult<PublicCollectionDto>(ToPublicCollections(collections, highlights), totalCount);
    }

    // The stories of a collection are the author's highlights of its tour. The tour name and the cover
    // image come from the oldest of them.
    private static List<PublicCollectionDto> ToPublicCollections(
        List<PublishedCollection> collections, List<AuthorTourHighlight> highlights)
    {
        return collections
            .Select(collection =>
            {
                var stories = highlights
                    .Where(highlight => highlight.AuthorId == collection.AuthorId
                        && highlight.TourId == collection.TourId)
                    .ToList();
                var oldest = stories.MinBy(highlight => highlight.PublishedAt)!;
                return new PublicCollectionDto(
                    collection.Id,
                    collection.Name,
                    collection.AuthorId,
                    null,
                    oldest.TourName,
                    collection.Tags,
                    oldest.Image,
                    stories.Count);
            })
            .ToList();
    }

    // The collection columns the public list is built from, before the highlights are joined in memory.
    private sealed record PublishedCollection(Guid Id, string Name, Guid AuthorId, Guid TourId, List<CollectionTag> Tags);

    private sealed record AuthorTourHighlight(Guid AuthorId, Guid TourId, string TourName, string Image, DateTime PublishedAt);

    public async Task<List<CollectionTourDto>> GetToursOfPublishedAsync()
    {
        // The highlights that make up a published collection (P1); the tour name comes from the oldest one.
        var highlights = await _dbContext.Stories
            .Where(story => story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour
                && _dbContext.TravelCollections.Any(collection =>
                    collection.Status == CollectionStatus.Published
                    && collection.AuthorId == story.AuthorId
                    && collection.TourId == story.Reference.ReferenceId))
            .Select(story => new { story.Reference.ReferenceId, story.Reference.Name, story.PublishedAt })
            .ToListAsync();

        return highlights
            .GroupBy(highlight => highlight.ReferenceId)
            .Select(group => new CollectionTourDto(group.Key, group.MinBy(highlight => highlight.PublishedAt)!.Name))
            .OrderBy(tour => tour.TourName)
            .ToList();
    }

    public async Task<PublicCollectionStoriesDto?> GetPublishedStoriesAsync(Guid viewerId, Guid collectionId)
    {
        var collection = await _dbContext.TravelCollections
            .Where(collection => collection.Id == collectionId && collection.Status == CollectionStatus.Published)
            .Select(collection => new { collection.AuthorId, collection.TourId })
            .SingleOrDefaultAsync();
        if (collection is null)
        {
            return null;
        }

        // The author's highlights of the tour, from oldest to newest (P5).
        var stories = await _dbContext.Stories
            .Where(story => story.AuthorId == collection.AuthorId
                && story.IsHighlight
                && story.Reference.Type == StoryReferenceType.Tour
                && story.Reference.ReferenceId == collection.TourId)
            .OrderBy(story => story.PublishedAt)
            .Select(story => new
            {
                TourName = story.Reference.Name,
                Story = new PublicCollectionStoryDto(
                    story.Id,
                    story.Image,
                    story.PublishedAt,
                    story.Likes.Any(like => like.UserId == viewerId))
            })
            .ToListAsync();
        var followsAuthor = await _dbContext.Follows.AnyAsync(follow =>
            follow.FollowerId == viewerId && follow.FollowedUserId == collection.AuthorId);

        return new PublicCollectionStoriesDto(
            collection.TourId,
            stories.First().TourName,
            followsAuthor,
            stories.Select(story => story.Story).ToList());
    }
}
