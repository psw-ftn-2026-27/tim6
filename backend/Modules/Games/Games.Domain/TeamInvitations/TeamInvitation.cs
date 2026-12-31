using Games.Domain.GroupHunts;
using Games.Domain.Teams;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamInvitations;

// The invitation of a team to one group hunt, which the invited members answer for fifteen minutes. It
// refers to the team by ID and copies the invited members and the group sizes when it is sent, so neither
// the team nor the hunt changes, and a later change of the team does not change who was invited. Every
// moment is in UTC.
public sealed class TeamInvitation : AggregateRoot
{
    // How long after sending the invited members may answer (P1).
    public static readonly TimeSpan ValidFor = TimeSpan.FromMinutes(15);

    private readonly List<Guid> _invitedIds = [];
    private readonly List<InvitationResponse> _responses = [];

    public Guid TeamId { get; private set; }
    public Guid HuntId { get; private set; }
    public Guid InviterId { get; private set; }
    // The members of the team when it was sent, without the inviter.
    public IReadOnlyList<Guid> InvitedIds => _invitedIds;
    public DateTime SentAt { get; private set; }
    public int MinGroupSize { get; private set; }
    public int MaxGroupSize { get; private set; }
    // The inviter's own "Going" is the first response.
    public IReadOnlyList<InvitationResponse> Responses => _responses;
    public TeamInvitationStatus Status { get; private set; }
    // The run the invitation set off as, or null while it has not (P7).
    public Guid? RunId { get; private set; }
    // Raised with every change: an answer, setting off, ending, recording the run, a withdrawal and a
    // cancellation. Of two requests that loaded the same invitation, only the first is saved, so two
    // answers at the same moment can neither lose one nor set off twice.
    public int Version { get; private set; }

    public DateTime ExpiresAt => SentAt + ValidFor;

    private TeamInvitation() { }

    // "Invite the team": the inviter goes at once. P9: an invitation that can never set off, because the
    // inviter and the invited are fewer than the smallest group, is not sent.
    public TeamInvitation(Team team, GroupHunt hunt, Guid inviterId, DateTime sentAt)
        : base(Guid.NewGuid())
    {
        TeamId = team.Id;
        HuntId = hunt.Id;
        InviterId = inviterId;
        _invitedIds.AddRange(team.Members.Select(member => member.TouristId).Where(touristId => touristId != inviterId));
        if (_invitedIds.Count + 1 < hunt.MinGroupSize)
        {
            throw new DomainException("The team is smaller than the smallest group of this hunt.");
        }

        SentAt = sentAt;
        MinGroupSize = hunt.MinGroupSize;
        MaxGroupSize = hunt.MaxGroupSize;
        Status = TeamInvitationStatus.Active;
        _responses.Add(new InvitationResponse(inviterId, true, sentAt));
    }

    public TimeSpan RemainingAt(DateTime now)
    {
        return now < ExpiresAt ? ExpiresAt - now : TimeSpan.Zero;
    }

    public bool IsInvited(Guid touristId)
    {
        return _invitedIds.Contains(touristId);
    }

    public bool HasAccepted(Guid touristId)
    {
        return _responses.Any(response => response.TouristId == touristId && response.IsGoing);
    }

    // Everyone who goes, in the order they accepted.
    public List<Guid> AcceptorIds()
    {
        return _responses
            .Where(response => response.IsGoing)
            .OrderBy(response => response.RespondedAt)
            .Select(response => response.TouristId)
            .ToList();
    }

    // "Going". A full invitation sets off at once and is no longer active, so the next "Going" is rejected
    // because of that (P1, P3).
    public void Accept(Guid touristId, DateTime now)
    {
        Respond(touristId, true, now);
    }

    // "Can't go" (P1, P2).
    public void Decline(Guid touristId, DateTime now)
    {
        Respond(touristId, false, now);
    }

    // P2, P3, P4, P8: after an answer the invitation sets off only when everyone invited answered or the
    // largest group is full, without the busy ones; at the deadline the free ones who accepted set off.
    // The first of them by accepting set off, up to the largest group. A hunt that no longer accepts
    // players, or too few free ones, ends it without setting off. A finished invitation does not change.
    public DepartureOutcome CheckDeparture(IReadOnlyCollection<Guid> busy, bool huntAcceptsPlayers, DateTime now)
    {
        if (Status != TeamInvitationStatus.Active)
        {
            return DepartureOutcome.Unchanged;
        }

        var free = AcceptorIds().Where(touristId => !busy.Contains(touristId)).ToList();
        var everyoneAnswered = _invitedIds.All(HasResponded);
        if (now < ExpiresAt && !everyoneAnswered && free.Count < MaxGroupSize)
        {
            return DepartureOutcome.Unchanged;
        }

        Version++;
        if (!huntAcceptsPlayers || free.Count < MinGroupSize)
        {
            Status = TeamInvitationStatus.EndedWithoutDeparture;
            return DepartureOutcome.EndedWithoutDeparture;
        }
        Status = TeamInvitationStatus.Departed;
        return DepartureOutcome.DepartedWith(free.Take(MaxGroupSize).ToList());
    }

    // The run is made from the outcome by the caller of CheckDeparture, so the run knows nothing of teams.
    public void RecordRun(Guid runId)
    {
        if (Status != TeamInvitationStatus.Departed || RunId is not null)
        {
            throw new DomainException("A run is recorded only once, for an invitation that set off.");
        }
        RunId = runId;
        Version++;
    }

    // P2: a member who leaves the team can't go, even after accepting and even as the inviter; the only
    // answer that changes. It does not check the departure. A member who joined the team after the
    // invitation was sent was not invited, so nothing changes.
    public void Withdraw(Guid touristId, DateTime now)
    {
        if (Status != TeamInvitationStatus.Active || (touristId != InviterId && !IsInvited(touristId)))
        {
            return;
        }
        _responses.RemoveAll(response => response.TouristId == touristId);
        _responses.Add(new InvitationResponse(touristId, false, now));
        Version++;
    }

    // The team stopped existing, so its invitation ends without setting off.
    public void Cancel()
    {
        if (Status == TeamInvitationStatus.Active)
        {
            Status = TeamInvitationStatus.EndedWithoutDeparture;
            Version++;
        }
    }

    private bool HasResponded(Guid touristId)
    {
        return _responses.Any(response => response.TouristId == touristId);
    }

    private void Respond(Guid touristId, bool isGoing, DateTime now)
    {
        if (Status != TeamInvitationStatus.Active)
        {
            throw new DomainException("The invitation has already set off or ended.");
        }
        if (now >= ExpiresAt)
        {
            throw new DomainException("The invitation has expired.");
        }
        if (!IsInvited(touristId))
        {
            throw new DomainException("Only an invited member can answer the invitation.");
        }
        if (HasResponded(touristId))
        {
            throw new DomainException("The invitation has already been answered.");
        }
        _responses.Add(new InvitationResponse(touristId, isGoing, now));
        Version++;
    }
}
