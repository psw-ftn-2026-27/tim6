using Microsoft.EntityFrameworkCore;
using Social.Application.TripReading;
using Social.Application.Trips;

namespace Social.Infrastructure.Persistence.Trips;

internal sealed class TripReadRepository : ITripReadRepository
{
    private readonly SocialDbContext _dbContext;

    public TripReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<MyTripDto>> GetByMemberAsync(Guid userId)
    {
        return _dbContext.Trips
            .Where(trip => trip.Members.Any(member => member.UserId == userId))
            .OrderBy(trip => trip.Period.StartDate)
            .Select(trip => new MyTripDto(
                trip.Id,
                trip.Name,
                new DestinationDto(trip.Destination.Name, trip.Destination.Latitude, trip.Destination.Longitude),
                trip.Period.StartDate,
                trip.Period.EndDate,
                trip.OwnerId == userId))
            .ToListAsync();
    }

    public Task<TripDto?> GetByIdForMemberAsync(Guid id, Guid userId)
    {
        return _dbContext.Trips
            .Where(trip => trip.Id == id && trip.Members.Any(member => member.UserId == userId))
            .Select(trip => new TripDto(
                trip.Id,
                trip.OwnerId,
                trip.Name,
                new DestinationDto(trip.Destination.Name, trip.Destination.Latitude, trip.Destination.Longitude),
                trip.Period.StartDate,
                trip.Period.EndDate))
            .FirstOrDefaultAsync();
    }
}
