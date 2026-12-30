using Shared.Domain.Exceptions;
using Social.Application.Trips;
using Social.Domain.Trips;

namespace Social.Application.TripMembership;

public sealed class TripMembershipService
{
    private readonly ITripRepository _tripRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TripMembershipService(ITripRepository tripRepository, IUnitOfWork unitOfWork)
    {
        _tripRepository = tripRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task AcceptInvitationAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);

        trip.AcceptInvitation(userId, DateOnly.FromDateTime(DateTime.UtcNow));
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeclineInvitationAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);

        trip.DeclineInvitation(userId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task LeaveAsync(Guid tripId, Guid userId)
    {
        var trip = await GetTripAsync(tripId);

        trip.Leave(userId);
        await _unitOfWork.SaveChangesAsync();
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
}
