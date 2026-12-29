using Social.Application.Following;
using Social.Domain.Trips;

namespace Social.Application.Trips;

// The one place a command loads both follows and invites a friend to a trip. Creating a trip and
// inviting later both need the same step, so it lives here instead of being repeated in each
// service. It does not save: the calling command saves once, at its end.
public sealed class TripFriendInviter
{
    private readonly IFollowRepository _followRepository;
    private readonly TripInviter _tripInviter;

    public TripFriendInviter(IFollowRepository followRepository, TripInviter tripInviter)
    {
        _followRepository = followRepository;
        _tripInviter = tripInviter;
    }

    public async Task InviteAsync(Trip trip, Guid userId, Guid inviteeId)
    {
        var creatorFollowsInvitee = await _followRepository.GetAsync(userId, inviteeId);
        var inviteeFollowsCreator = await _followRepository.GetAsync(inviteeId, userId);

        _tripInviter.Invite(trip, userId, inviteeId, creatorFollowsInvitee, inviteeFollowsCreator, DateTime.UtcNow);
    }
}
