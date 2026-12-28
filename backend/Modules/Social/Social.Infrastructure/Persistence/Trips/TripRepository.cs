using Microsoft.EntityFrameworkCore;
using Social.Application.Trips;
using Social.Domain.Trips;

namespace Social.Infrastructure.Persistence.Trips;

internal sealed class TripRepository : ITripRepository
{
    private readonly SocialDbContext _dbContext;

    public TripRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Trip?> GetByIdAsync(Guid id)
    {
        return _dbContext.Trips.FirstOrDefaultAsync(trip => trip.Id == id);
    }

    public void Add(Trip trip)
    {
        _dbContext.Trips.Add(trip);
    }

    public void Remove(Trip trip)
    {
        _dbContext.Trips.Remove(trip);
    }
}
