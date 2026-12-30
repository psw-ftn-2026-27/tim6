using Identity.Contracts;
using Shared.Domain.Exceptions;
using Social.Application.Trips;

namespace Social.Application.TripInvitations;

public sealed class TripInvitationsQueries
{
    private readonly ITripReadRepository _tripReadRepository;
    private readonly ITripRepository _tripRepository;
    private readonly IIdentityApi _identityApi;

    public TripInvitationsQueries(
        ITripReadRepository tripReadRepository,
        ITripRepository tripRepository,
        IIdentityApi identityApi)
    {
        _tripReadRepository = tripReadRepository;
        _tripRepository = tripRepository;
        _identityApi = identityApi;
    }

    public async Task<List<TripInvitationDto>> GetPendingInvitationsAsync(Guid tripId, Guid userId)
    {
        await EnsureCreatorAsync(tripId, userId);

        var invitations = await _tripReadRepository.GetInvitationsAsync(tripId);
        var users = await _identityApi.GetUsersByIdsAsync(invitations.Select(invitation => invitation.UserId));

        return invitations
            .Select(invitation => invitation with { UserEmail = users.GetValueOrDefault(invitation.UserId)?.Email })
            .ToList();
    }

    private async Task EnsureCreatorAsync(Guid tripId, Guid userId)
    {
        var trip = await _tripRepository.GetByIdAsync(tripId);
        if (trip is null)
        {
            throw new NotFoundException($"Trip {tripId} does not exist.");
        }
        if (trip.OwnerId != userId)
        {
            throw new DomainException("Only the creator of the trip can see its pending invitations.");
        }
    }
}
