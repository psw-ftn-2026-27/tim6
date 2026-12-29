using Shared.Domain.Exceptions;
using Social.Application.Trips;
using Social.Domain.Trips;

namespace Social.Application.TripInvitations;

public sealed class TripInvitationsService
{
    private readonly ITripRepository _tripRepository;
    private readonly TripFriendInviter _friendInviter;
    private readonly IUnitOfWork _unitOfWork;

    public TripInvitationsService(
        ITripRepository tripRepository,
        TripFriendInviter friendInviter,
        IUnitOfWork unitOfWork)
    {
        _tripRepository = tripRepository;
        _friendInviter = friendInviter;
        _unitOfWork = unitOfWork;
    }

    public async Task InviteAsync(Guid tripId, Guid userId, InviteFriendsDto dto)
    {
        var trip = await GetTripAsync(tripId);

        foreach (var inviteeId in dto.InviteeIds)
        {
            await _friendInviter.InviteAsync(trip, userId, inviteeId);
        }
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
