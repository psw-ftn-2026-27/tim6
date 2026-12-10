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
            .Select(story => new
            {
                TourId = story.Reference.ReferenceId,
                TourName = story.Reference.Name,
                story.Image,
                story.PublishedAt
            })
            .ToListAsync();
        var collections = await _dbContext.TravelCollections
            .Where(collection => collection.AuthorId == authorId)
            .Select(collection => new
            {
                collection.TourId,
                Collection = new MyCollectionDto(collection.Id, collection.Name, collection.Tags, collection.Status)
            })
            .ToDictionaryAsync(collection => collection.TourId, collection => collection.Collection);

        // The cover image and the tour name come from the oldest story of the group.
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
}
