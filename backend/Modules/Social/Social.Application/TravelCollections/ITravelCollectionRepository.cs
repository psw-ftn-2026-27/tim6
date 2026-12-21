using Social.Domain.TravelCollections;

namespace Social.Application.TravelCollections;

public interface ITravelCollectionRepository
{
    Task<TravelCollection?> GetByIdAsync(Guid id);
    Task<TravelCollection?> GetByAuthorAndTourAsync(Guid authorId, Guid tourId);
    void Add(TravelCollection collection);
    void Remove(TravelCollection collection);
}
