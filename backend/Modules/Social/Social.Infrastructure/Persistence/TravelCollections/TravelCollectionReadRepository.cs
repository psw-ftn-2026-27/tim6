using Microsoft.EntityFrameworkCore;
using Social.Application.TravelCollectionAuthoring;
using Social.Application.TravelCollections;
using Social.Domain.Stories;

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
}
