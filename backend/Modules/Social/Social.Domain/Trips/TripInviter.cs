using Shared.Domain.Exceptions;
using Social.Domain.Following;

namespace Social.Domain.Trips;

// Only users who follow each other can plan a trip together (P2). The rule spans the trip and
// both follows, so it does not fit into the trip alone.
public sealed class TripInviter
{
    public void Invite(
        Trip trip,
        Guid creatorId,
        Guid inviteeId,
        Follow? creatorFollowsInvitee,
        Follow? inviteeFollowsCreator,
        DateTime now)
    {
        if (creatorFollowsInvitee is null || inviteeFollowsCreator is null)
        {
            throw new DomainException("Only a user you follow and who follows you back can be invited to the trip.");
        }

        trip.Invite(creatorId, inviteeId, now);
    }
}
