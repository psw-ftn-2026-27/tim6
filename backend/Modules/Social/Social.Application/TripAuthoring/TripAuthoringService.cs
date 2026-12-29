using Shared.Domain.Exceptions;
using Social.Application.Following;
using Social.Application.Trips;
using Social.Domain.Trips;

namespace Social.Application.TripAuthoring;

public sealed class TripAuthoringService
{
    private readonly ITripRepository _tripRepository;
    private readonly IFollowRepository _followRepository;
    private readonly TripInviter _tripInviter;
    private readonly IUnitOfWork _unitOfWork;

    public TripAuthoringService(
        ITripRepository tripRepository,
        IFollowRepository followRepository,
        TripInviter tripInviter,
        IUnitOfWork unitOfWork)
    {
        _tripRepository = tripRepository;
        _followRepository = followRepository;
        _tripInviter = tripInviter;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> CreateAsync(Guid userId, CreateTripDto dto)
    {
        var destination = new Destination(dto.Destination.Name, dto.Destination.Latitude, dto.Destination.Longitude);
        var period = new TripPeriod(dto.StartDate, dto.EndDate);
        var trip = new Trip(userId, dto.Name, destination, period, Today());

        foreach (var inviteeId in dto.InviteeIds ?? [])
        {
            await InviteFriendAsync(trip, userId, inviteeId);
        }
        _tripRepository.Add(trip);
        await _unitOfWork.SaveChangesAsync();

        return trip.Id;
    }

    public async Task UpdateAsync(Guid tripId, Guid userId, UpdateTripDto dto)
    {
        var trip = await GetTripAsync(tripId);

        trip.Update(userId, dto.Name, new TripPeriod(dto.StartDate, dto.EndDate), Today());
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);

        trip.Delete(userId);
        _tripRepository.Remove(trip);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task InviteFriendAsync(Trip trip, Guid userId, Guid inviteeId)
    {
        var creatorFollowsInvitee = await _followRepository.GetAsync(userId, inviteeId);
        var inviteeFollowsCreator = await _followRepository.GetAsync(inviteeId, userId);

        _tripInviter.Invite(trip, userId, inviteeId, creatorFollowsInvitee, inviteeFollowsCreator, DateTime.UtcNow);
    }

    private async Task<Trip> GetTripAsync(Guid tripId)
    {
        var trip = await _tripRepository.GetByIdAsync(tripId);
        if (trip is null)
        {
            throw new NotFoundException($"Trip {tripId} does not exist.");
        }
        return trip;
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
