using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.GroupHuntRuns;

// A group that formed in the waiting room of a group hunt and plays it together, one station at a
// time. The run never copies or changes the hunt: a published hunt does not change, so the methods
// receive it and only read its stations.
public sealed class GroupHuntRun : AggregateRoot
{
    // How long after forming a run in progress keeps its members from going on another hunt. A run has no
    // way to give up, so a group that went home would otherwise keep its members busy forever.
    public static readonly TimeSpan MaxDuration = TimeSpan.FromHours(3);

    private readonly List<Guid> _members = [];
    private readonly List<AssignedClue> _assignedClues = [];
    private readonly List<Arrival> _arrivals = [];
    private readonly List<FoundStation> _foundStations = [];

    public Guid HuntId { get; private set; }
    // The tourists of the group, in the order they joined the waiting room.
    public IReadOnlyList<Guid> Members => _members;
    public DateTime FormedAt { get; private set; }
    public GroupHuntRunStatus Status { get; private set; }
    public int ActiveStationNumber { get; private set; }
    // The duration is computed from FormedAt and CompletedAt and is not stored (P8).
    public DateTime? CompletedAt { get; private set; }
    // The clues of the active station; replaced as a whole when a station unlocks (P1).
    public IReadOnlyList<AssignedClue> AssignedClues => _assignedClues;
    // The arrivals at the active station; cleared as a whole when it is found.
    public IReadOnlyList<Arrival> Arrivals => _arrivals;
    public IReadOnlyList<FoundStation> FoundStations => _foundStations;

    private GroupHuntRun() { }

    // The first station unlocks as soon as the group forms (P1). The random source comes from outside,
    // so tests can fix it.
    public GroupHuntRun(GroupHunt hunt, IEnumerable<Guid> members, DateTime formedAt, Random random)
        : base(Guid.NewGuid())
    {
        HuntId = hunt.Id;
        _members.AddRange(members);
        FormedAt = formedAt;
        Status = GroupHuntRunStatus.InProgress;
        ActiveStationNumber = 1;
        UnlockStation(hunt, random);
    }

    // The member's "I'm here". The hunt's status is not checked: a group of a retired hunt may finish.
    public CheckInResult CheckIn(CheckInRequest request, GroupHunt hunt, Random random)
    {
        var touristId = request.TouristId;
        var now = request.Moment;
        EnsureMember(touristId);
        EnsureInProgress();
        EnsureRunOf(hunt);

        // P3: outside the radius nothing is recorded, and neither distance nor direction is told.
        var station = ActiveStation(hunt);
        if (!Challenge.IsWithinRadius(station.Location!, station.RadiusInMeters!.Value, request.Position))
        {
            throw new DomainException("Not the right place.");
        }

        // P5: a newer arrival of the same member replaces the earlier one, so it never counts as a
        // second member; the newest arrival is also the closest to another member's (P4).
        _arrivals.RemoveAll(arrival => arrival.TouristId == touristId);
        _arrivals.Add(new Arrival(touristId, now));
        if (!_arrivals.Any(arrival => arrival.TouristId != touristId && arrival.IsValidAt(now)))
        {
            return CheckInResult.Waiting;
        }

        return FindStation(hunt, now, random);
    }

    // P7, P8: the active station is recorded as found and its arrivals cleared; the last one
    // completes the hunt, any other unlocks the next station.
    private CheckInResult FindStation(GroupHunt hunt, DateTime now, Random random)
    {
        _foundStations.Add(new FoundStation(ActiveStationNumber, now));
        _arrivals.Clear();
        if (ActiveStationNumber == hunt.Stations.Count)
        {
            Status = GroupHuntRunStatus.Succeeded;
            CompletedAt = now;
            return CheckInResult.HuntCompleted;
        }

        ActiveStationNumber++;
        UnlockStation(hunt, random);
        return CheckInResult.StationFound;
    }

    // The members who wait at the active station; expired arrivals are not shown (P6).
    public List<Arrival> WaitingArrivals(DateTime now)
    {
        return _arrivals.Where(arrival => arrival.IsValidAt(now)).ToList();
    }

    // The only place of the rule that playing a hunt keeps the members busy, used when a team is invited,
    // when an invitation is accepted and when it sets off. A run may still be completed later, but it no
    // longer keeps its members busy (team invitation P5, P8).
    public bool KeepsMembersBusyAt(DateTime now)
    {
        return Status == GroupHuntRunStatus.InProgress && now < FormedAt + MaxDuration;
    }

    // P1: the clues are shuffled and dealt in turn, so every clue goes to exactly one member and two
    // members' counts differ by at most one.
    private void UnlockStation(GroupHunt hunt, Random random)
    {
        var clues = ActiveStation(hunt).Clues.ToArray();
        random.Shuffle(clues);

        _assignedClues.Clear();
        for (var i = 0; i < clues.Length; i++)
        {
            _assignedClues.Add(new AssignedClue(_members[i % _members.Count], clues[i]));
        }
    }

    private Station ActiveStation(GroupHunt hunt)
    {
        return hunt.Stations.Single(station => station.Number == ActiveStationNumber);
    }

    private void EnsureMember(Guid touristId)
    {
        if (!_members.Contains(touristId))
        {
            throw new DomainException("Only a member of the group plays its group hunt.");
        }
    }

    private void EnsureInProgress()
    {
        if (Status != GroupHuntRunStatus.InProgress)
        {
            throw new DomainException("This group hunt is already completed.");
        }
    }

    private void EnsureRunOf(GroupHunt hunt)
    {
        if (hunt.Id != HuntId)
        {
            throw new DomainException("This is not the group hunt of the run.");
        }
    }
}
