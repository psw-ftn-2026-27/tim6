using Microsoft.EntityFrameworkCore;
using Social.Application.TripInvitations;
using Social.Application.TripMembership;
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
                trip.Period.EndDate,
                trip.Members.Select(member => new TripMemberDto(member.UserId, null)).ToList()))
            .FirstOrDefaultAsync();
    }

    public Task<List<TripInvitationDto>> GetInvitationsAsync(Guid tripId)
    {
        return _dbContext.Trips
            .Where(trip => trip.Id == tripId)
            .SelectMany(trip => trip.Invitations)
            .Select(invitation => new TripInvitationDto(invitation.UserId, null, invitation.SentAt))
            .ToListAsync();
    }

    public Task<List<ReceivedTripInvitationDto>> GetInvitationsForUserAsync(Guid userId)
    {
        return _dbContext.Trips
            .Where(trip => trip.Invitations.Any(invitation => invitation.UserId == userId))
            .OrderBy(trip => trip.Period.StartDate)
            .Select(trip => new ReceivedTripInvitationDto(
                trip.Id,
                trip.OwnerId,
                null,
                trip.Name,
                new DestinationDto(trip.Destination.Name, trip.Destination.Latitude, trip.Destination.Longitude),
                trip.Period.StartDate,
                trip.Period.EndDate))
            .ToListAsync();
    }

    public Task<List<Guid>> GetCompanionIdsAsync(Guid userId, DateOnly date)
    {
        return _dbContext.Trips
            .Where(trip => trip.Period.StartDate <= date && trip.Period.EndDate >= date)
            .Where(trip => trip.Members.Any(member => member.UserId == userId))
            .SelectMany(trip => trip.Members)
            .Where(member => member.UserId != userId)
            .Select(member => member.UserId)
            .Distinct()
            .ToListAsync();
    }
}
