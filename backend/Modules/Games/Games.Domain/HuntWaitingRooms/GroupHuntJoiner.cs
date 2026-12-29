using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntWaitingRooms;

// Joining a waiting room spans the hunt, the explorer's other waiting rooms and their progress on
// the hunt, so the rules that guard it live here and not in one of those aggregates (P1, P2, P3).
public sealed class GroupHuntJoiner
{
    // The aggregates the rules span, as named by the design, and the request they decide on.
    public WaitingRoomOutcome Join(GroupHunt hunt, HuntWaitingRoom room, IEnumerable<HuntWaitingRoom> otherRoomsOfTourist,
        ChallengeProgress? progress, JoinRequest request)
    {
        hunt.EnsureAcceptsPlayers();
        EnsureWithinMeetingArea(room, request.Position);
        EnsureNotWaitingElsewhere(room, otherRoomsOfTourist, request.TouristId, request.Moment);
        progress?.EnsureNotSolved();

        return room.Join(request.TouristId, request.Moment);
    }

    // P1
    private static void EnsureWithinMeetingArea(HuntWaitingRoom room, Location position)
    {
        if (!Challenge.IsWithinRadius(room.MeetingPoint, GroupHunt.ActivationRadius, position))
        {
            throw new DomainException($"A waiting room is entered only within {GroupHunt.ActivationRadius} m of the meeting point.");
        }
    }

    // P2: a waiter who is no longer counted has already left the other room.
    private static void EnsureNotWaitingElsewhere(HuntWaitingRoom room, IEnumerable<HuntWaitingRoom> otherRoomsOfTourist,
        Guid touristId, DateTime now)
    {
        if (otherRoomsOfTourist.Any(other => other.HuntId != room.HuntId && other.IsCounted(touristId, now)))
        {
            throw new DomainException("An explorer waits in at most one waiting room at a time.");
        }
    }
}
