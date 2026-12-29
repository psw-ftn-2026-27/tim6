using Shared.Domain.Exceptions;
using Social.Application.Following;
using Social.Application.Trips;
using Social.Domain.Trips;

namespace Social.Application.TripInvitations;

public sealed class TripInvitationsService
{
    private readonly ITripRepository _tripRepository;
    private readonly IFollowRepository _followRepository;
    private readonly TripInviter _tripInviter;
    private readonly IUnitOfWork _unitOfWork;

    public TripInvitationsService(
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

    public async Task InviteAsync(Guid tripId, Guid userId, InviteFriendsDto dto)
    {
        var trip = await GetTripAsync(tripId);

        foreach (var inviteeId in dto.InviteeIds)
        {
            await InviteFriendAsync(trip, userId, inviteeId);
        }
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
}
