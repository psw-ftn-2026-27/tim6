using Games.Domain.GroupHuntRuns;
using Games.Domain.Teams;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.TeamOffers;

// The offer "Stay a team" after one successful run, which its members accept for ten minutes after the
// last station is found. It copies the members and the moment of completion from the run, so the run
// does not change. Every moment is in UTC.
public sealed class TeamOffer : AggregateRoot
{
    // How long after the last station is found the members may accept (P1).
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(10);

    private readonly List<Guid> _runMembers = [];
    private readonly List<Acceptance> _acceptances = [];

    public Guid RunId { get; private set; }
    // The name of the hunt, from which the name of a new team is made.
    public string HuntName { get; private set; }
    public IReadOnlyList<Guid> RunMembers => _runMembers;
    public DateTime HuntCompletedAt { get; private set; }
    public IReadOnlyList<Acceptance> Acceptances => _acceptances;
    // The team that formed from the offer, or null while none did (P2).
    public Guid? TeamId { get; private set; }
    // The outcome of the last acceptance: everyone who accepted is already together in one team (P3).
    public bool AcceptorsAlreadyTogether { get; private set; }
    // Raised with every new acceptance. Of two requests that loaded the same offer, only the first is
    // saved, so two acceptances at the same moment cannot form two teams.
    public int Version { get; private set; }

    public DateTime ClosesAt => HuntCompletedAt + Window;

    private TeamOffer()
    {
        HuntName = null!;
    }

    // P1: an offer is made only after a successful run.
    public TeamOffer(GroupHuntRun run, string huntName)
        : base(Guid.NewGuid())
    {
        if (run.Status != GroupHuntRunStatus.Succeeded || run.CompletedAt is null)
        {
            throw new DomainException("A team can be offered only after a successful group hunt.");
        }

        RunId = run.Id;
        HuntName = huntName;
        _runMembers.AddRange(run.Members);
        HuntCompletedAt = run.CompletedAt.Value;
    }

    public bool IsOpenAt(DateTime now)
    {
        return now <= ClosesAt;
    }

    public TimeSpan RemainingAt(DateTime now)
    {
        return IsOpenAt(now) ? ClosesAt - now : TimeSpan.Zero;
    }

    public bool HasAccepted(Guid touristId)
    {
        return _acceptances.Any(acceptance => acceptance.TouristId == touristId);
    }

    public List<Guid> AcceptorIds()
    {
        return _acceptances.Select(acceptance => acceptance.TouristId).ToList();
    }

    // P1: only a member of the run accepts, and only within ten minutes. P8: a repeated acceptance changes
    // nothing and returns false. A new acceptance clears the outcome of the previous one.
    public bool Accept(Guid touristId, DateTime now)
    {
        if (!_runMembers.Contains(touristId))
        {
            throw new DomainException("Only a member of the group hunt can stay in its team.");
        }
        if (!IsOpenAt(now))
        {
            throw new DomainException("The time to stay a team has run out.");
        }
        if (HasAccepted(touristId))
        {
            return false;
        }

        _acceptances.Add(new Acceptance(touristId, now));
        AcceptorsAlreadyTogether = false;
        Version++;
        return true;
    }

    internal void RecordTeam(Guid teamId)
    {
        TeamId = teamId;
    }

    internal void RecordAcceptorsAlreadyTogether()
    {
        AcceptorsAlreadyTogether = true;
    }

    // The state is decided here, so the page and the command cannot disagree about it. The number of the
    // explorer's teams and the current members of the formed team come from the team aggregates; the
    // members are null when the formed team no longer exists, or when no team formed.
    public TeamOfferState StateFor(Guid touristId, int teamCountOfTourist, IReadOnlyCollection<Guid>? formedTeamMemberIds,
        DateTime now)
    {
        if (TeamId is not null && formedTeamMemberIds is null)
        {
            return TeamOfferState.TeamNoLongerExists;
        }
        return HasAccepted(touristId)
            ? StateOfAcceptor(touristId, formedTeamMemberIds, now)
            : StateOfOtherMember(teamCountOfTourist, now);
    }

    // An acceptor who left the formed team, or was left out of it for having five teams, is not in it.
    private TeamOfferState StateOfAcceptor(Guid touristId, IReadOnlyCollection<Guid>? formedTeamMemberIds, DateTime now)
    {
        if (formedTeamMemberIds is not null)
        {
            return formedTeamMemberIds.Contains(touristId) ? TeamOfferState.TeamFormed : TeamOfferState.NotInFormedTeam;
        }
        if (AcceptorsAlreadyTogether)
        {
            return TeamOfferState.AlreadyTogether;
        }
        return IsOpenAt(now) ? TeamOfferState.Waiting : TeamOfferState.NobodyElseAccepted;
    }

    // P1, P4
    private TeamOfferState StateOfOtherMember(int teamCountOfTourist, DateTime now)
    {
        if (!IsOpenAt(now))
        {
            return TeamOfferState.Expired;
        }
        return teamCountOfTourist >= Team.MaxTeamsPerTourist ? TeamOfferState.HasFiveTeams : TeamOfferState.CanAccept;
    }
}
