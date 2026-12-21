using Microsoft.EntityFrameworkCore;
using Social.Application.TravelCollections;
using Social.Domain.TravelCollections;

namespace Social.Infrastructure.Persistence.TravelCollections;

internal sealed class TravelCollectionRepository : ITravelCollectionRepository
{
    private readonly SocialDbContext _dbContext;

    public TravelCollectionRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<TravelCollection?> GetByIdAsync(Guid id)
    {
        return _dbContext.TravelCollections.FirstOrDefaultAsync(collection => collection.Id == id);
    }

    public Task<TravelCollection?> GetByAuthorAndTourAsync(Guid authorId, Guid tourId)
    {
        return _dbContext.TravelCollections.FirstOrDefaultAsync(collection =>
            collection.AuthorId == authorId && collection.TourId == tourId);
    }

    public void Add(TravelCollection collection)
    {
        _dbContext.TravelCollections.Add(collection);
    }

    public void Remove(TravelCollection collection)
    {
        _dbContext.TravelCollections.Remove(collection);
    }
}
