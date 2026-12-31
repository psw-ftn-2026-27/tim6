using Games.Domain.ChallengeProgresses;
using Games.Domain.GroupHunts;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamInvitations;

// The rules of a team invitation that span more than the invitation: the team's other invitation, the
// explorers' runs, waiting rooms and other invitations, and their progress on the hunt. They hold for the
// inviter and for the invited alike (P1, P5, P6, P8).
public sealed class TeamInviter
{
    // P1, P5, P6: the team has no other active invitation, the inviter is its member, the hunt accepts
    // players and the inviter is free to go.
    public TeamInvitation Invite(Team team, GroupHunt hunt, Guid inviterId, TeamInvitation? activeInvitationOfTeam,
        PlayerCommitments commitmentsOfInviter, ChallengeProgress? progressOfInviter, DateTime now)
    {
        if (activeInvitationOfTeam is not null)
        {
            throw new DomainException("The team already has an active invitation.");
        }
        if (!team.IsMember(inviterId))
        {
            throw new DomainException("Only a member of the team can invite it.");
        }
        hunt.EnsureAcceptsPlayers();
        EnsureFree(inviterId, null, commitmentsOfInviter, progressOfInviter, now);

        return new TeamInvitation(team, hunt, inviterId, now);
    }

    // P5, P6: "Going" only from an invited member who is free to go.
    public void Accept(TeamInvitation invitation, Guid touristId, PlayerCommitments commitments,
        ChallengeProgress? progress, DateTime now)
    {
        EnsureFree(touristId, invitation.Id, commitments, progress, now);
        invitation.Accept(touristId, now);
    }

    // P8: who accepted and became busy in the meantime does not count and does not set off.
    public DepartureOutcome CheckDeparture(TeamInvitation invitation, PlayerCommitments commitmentsOfAcceptors,
        bool huntAcceptsPlayers, DateTime now)
    {
        var busy = invitation.AcceptorIds()
            .Where(touristId => ReasonNotFree(touristId, invitation.Id, commitmentsOfAcceptors, null, now) is not null)
            .ToList();
        return invitation.CheckDeparture(busy, huntAcceptsPlayers, now);
    }

    // The one place of the rule why an explorer cannot go now, or null when they can; the page shows it and
    // the commands check it again. The invitation the explorer answers is not "another" invitation. Without
    // a progress the hunt is not asked about, as when the team has no invitation yet (P5, P6).
    public NotFreeReason? ReasonNotFree(Guid touristId, Guid? invitationId, PlayerCommitments commitments,
        ChallengeProgress? progress, DateTime now)
    {
        if (commitments.Runs.Any(run => run.Members.Contains(touristId) && run.KeepsMembersBusyAt(now)))
        {
            return NotFreeReason.PlayingHunt;
        }
        if (commitments.Rooms.Any(room => room.IsCounted(touristId, now)))
        {
            return NotFreeReason.WaitingInRoom;
        }
        if (commitments.Invitations.Any(other => other.Id != invitationId
                && other.Status == TeamInvitationStatus.Active && other.HasAccepted(touristId)))
        {
            return NotFreeReason.AcceptedAnotherInvitation;
        }
        if (progress is not null && progress.TouristId == touristId && progress.IsSolved())
        {
            return NotFreeReason.SolvedHunt;
        }
        return null;
    }

    private void EnsureFree(Guid touristId, Guid? invitationId, PlayerCommitments commitments, ChallengeProgress? progress,
        DateTime now)
    {
        var reason = ReasonNotFree(touristId, invitationId, commitments, progress, now);
        if (reason is not null)
        {
            throw new DomainException(MessageOf(reason.Value));
        }
    }

    private static string MessageOf(NotFreeReason reason)
    {
        return reason switch
        {
            NotFreeReason.PlayingHunt => "You are playing a group hunt; finish it first.",
            NotFreeReason.WaitingInRoom => "You are waiting in a waiting room; leave it first.",
            NotFreeReason.AcceptedAnotherInvitation => "You have already accepted another team invitation.",
            _ => "You have already solved this group hunt."
        };
    }
}
