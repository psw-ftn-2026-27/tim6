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
        var highlights = await ToTourHighlightsAsync(TourHighlights().Where(story => story.AuthorId == authorId));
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

    // One group per tour, ordered by tour name.
    private static List<TravelCollectionGroupDto> ToGroups(
        List<TourHighlight> highlights, Dictionary<Guid, MyCollectionDto> collections)
    {
        return highlights
            .GroupBy(highlight => highlight.TourId)
            .Select(group =>
            {
                var oldest = Oldest(group);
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

    public async Task<PageResult<PublicCollectionDto>> GetPublishedAsync(
        PublicCollectionFilterDto filter, int page, int pageSize)
    {
        // Only published collections, of every author (P1, P2).
        var published = ApplyFilters(PublicCollections(), filter);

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
        var highlights = await ToTourHighlightsAsync(TourHighlights().Where(story =>
            authorIds.Contains(story.AuthorId) && tourIds.Contains(story.Reference.ReferenceId)));

        return new PageResult<PublicCollectionDto>(ToPublicCollections(collections, highlights), totalCount);
    }

    // The selected tour, if any, and one condition per selected tag, so a collection must have all of them (P3, P4).
    private static IQueryable<TravelCollection> ApplyFilters(
        IQueryable<TravelCollection> collections, PublicCollectionFilterDto filter)
    {
        if (filter.TourId is not null)
        {
            collections = collections.Where(collection => collection.TourId == filter.TourId);
        }
        foreach (var tag in filter.Tags)
        {
            collections = collections.Where(collection => collection.Tags.Contains(tag));
        }
        return collections;
    }

    // A published collection whose author still has a highlight of its tour. P8 dissolves the collection
    // with its last highlight; this keeps a collection left without one by concurrent deletes out of view.
    private IQueryable<TravelCollection> PublicCollections()
    {
        var tourHighlights = TourHighlights();
        return _dbContext.TravelCollections.Where(collection =>
            collection.Status == CollectionStatus.Published
            && tourHighlights.Any(story => story.AuthorId == collection.AuthorId
                && story.Reference.ReferenceId == collection.TourId));
    }

    // The stories of a collection are the author's highlights of its tour. A collection whose last
    // highlight was removed after the page was read has no stories left and is left out of the page.
    private static List<PublicCollectionDto> ToPublicCollections(
        List<PublishedCollection> collections, List<TourHighlight> highlights)
    {
        return collections
            .Select(collection => (
                Collection: collection,
                Stories: highlights
                    .Where(highlight => highlight.AuthorId == collection.AuthorId
                        && highlight.TourId == collection.TourId)
                    .ToList()))
            .Where(item => item.Stories.Count > 0)
            .Select(item =>
            {
                var oldest = Oldest(item.Stories);
                return new PublicCollectionDto(
                    item.Collection.Id,
                    item.Collection.Name,
                    item.Collection.AuthorId,
                    null,
                    oldest.TourName,
                    item.Collection.Tags,
                    oldest.Image,
                    item.Stories.Count);
            })
            .ToList();
    }

    // The collection columns the public list is built from, before the highlights are joined in memory.
    private sealed record PublishedCollection(Guid Id, string Name, Guid AuthorId, Guid TourId, List<CollectionTag> Tags);

    public async Task<List<CollectionTourDto>> GetToursOfPublishedAsync()
    {
        // The highlights that make up a published collection (P1).
        var highlights = await ToTourHighlightsAsync(TourHighlights().Where(story =>
            _dbContext.TravelCollections.Any(collection =>
                collection.Status == CollectionStatus.Published
                && collection.AuthorId == story.AuthorId
                && collection.TourId == story.Reference.ReferenceId)));

        return highlights
            .GroupBy(highlight => highlight.TourId)
            .Select(group => new CollectionTourDto(group.Key, Oldest(group).TourName))
            .OrderBy(tour => tour.TourName)
            .ToList();
    }

    public async Task<PublicCollectionStoriesDto?> GetPublishedStoriesAsync(Guid viewerId, Guid collectionId)
    {
        var collection = await PublicCollections()
            .Where(collection => collection.Id == collectionId)
            .Select(collection => new { collection.AuthorId, collection.TourId })
            .SingleOrDefaultAsync();
        if (collection is null)
        {
            return null;
        }

        return await GetCollectionStoriesAsync(viewerId, collection.AuthorId, collection.TourId);
    }

    // The author's highlights of the tour, from oldest to newest (P5), with whether the viewer liked each.
    private async Task<PublicCollectionStoriesDto?> GetCollectionStoriesAsync(Guid viewerId, Guid authorId, Guid tourId)
    {
        var stories = await TourHighlights()
            .Where(story => story.AuthorId == authorId && story.Reference.ReferenceId == tourId)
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
        // The last highlight may have been removed after the collection was read; then the collection is gone (P8).
        if (stories.Count == 0)
        {
            return null;
        }

        // The stories run from the oldest, so the first one gives the tour name, as Oldest does elsewhere.
        // Whether the viewer follows the author is left to the queries class.
        return new PublicCollectionStoriesDto(
            authorId,
            tourId,
            stories[0].TourName,
            false,
            stories.Select(story => story.Story).ToList());
    }

    // The highlights about a tour: the stories that groups and collections are made of (P1).
    private IQueryable<Story> TourHighlights()
    {
        return _dbContext.Stories
            .Where(story => story.IsHighlight && story.Reference.Type == StoryReferenceType.Tour);
    }

    private static Task<List<TourHighlight>> ToTourHighlightsAsync(IQueryable<Story> highlights)
    {
        return highlights
            .Select(story => new TourHighlight(
                story.AuthorId,
                story.Reference.ReferenceId,
                story.Reference.Name,
                story.Image,
                story.PublishedAt))
            .ToListAsync();
    }

    // The tour name and the cover image of a group or a collection come from its oldest highlight.
    private static TourHighlight Oldest(IEnumerable<TourHighlight> highlights)
    {
        return highlights.MinBy(highlight => highlight.PublishedAt)!;
    }

    // The part of a tour highlight that groups and collections are built from.
    private sealed record TourHighlight(Guid AuthorId, Guid TourId, string TourName, string Image, DateTime PublishedAt);
}
