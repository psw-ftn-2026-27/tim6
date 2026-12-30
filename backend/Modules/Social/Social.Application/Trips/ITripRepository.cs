using Social.Domain.Trips;

namespace Social.Application.Trips;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(Guid id);
    void Add(Trip trip);
    void Remove(Trip trip);
}
