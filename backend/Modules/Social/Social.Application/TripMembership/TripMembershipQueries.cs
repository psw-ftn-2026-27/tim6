using Identity.Contracts;
using Social.Application.Trips;

namespace Social.Application.TripMembership;

public sealed class TripMembershipQueries
{
    private readonly ITripReadRepository _tripReadRepository;
    private readonly IIdentityApi _identityApi;

    public TripMembershipQueries(ITripReadRepository tripReadRepository, IIdentityApi identityApi)
    {
        _tripReadRepository = tripReadRepository;
        _identityApi = identityApi;
    }

    public async Task<List<ReceivedTripInvitationDto>> GetMyInvitationsAsync(Guid userId)
    {
        var invitations = await _tripReadRepository.GetInvitationsForUserAsync(userId);
        var owners = await _identityApi.GetUsersByIdsAsync(invitations.Select(invitation => invitation.OwnerId));

        return invitations
            .Select(invitation => invitation with { OwnerEmail = owners.GetValueOrDefault(invitation.OwnerId)?.Email })
            .ToList();
    }
}
