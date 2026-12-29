using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.HuntWaitingRooms;

// The one waiting room of a group hunt, where explorers gather until a group forms. It is a root of
// its own, because explorers change it every few seconds and an administrator changes the hunt. It
// keeps the meeting point and the group sizes of its hunt, which do not change once the hunt is
// published, so a signal does not load the hunt. Every moment is in UTC.
public sealed class HuntWaitingRoom : AggregateRoot
{
    // How long the room waits for a full group once the smallest group is counted (P6).
    private static readonly TimeSpan FormationTimeout = TimeSpan.FromMinutes(10);

    private readonly List<Waiter> _waiters = [];

    public Guid HuntId { get; private set; }
    public Location MeetingPoint { get; private set; }
    public int MinGroupSize { get; private set; }
    public int MaxGroupSize { get; private set; }
    public IReadOnlyList<Waiter> Waiters => _waiters.OrderBy(waiter => waiter.JoinedAt).ToList();
    // When the formation deadline expires, or null while none runs (P6).
    public DateTime? FormationDeadline { get; private set; }

    private HuntWaitingRoom()
    {
        MeetingPoint = null!;
    }

    public HuntWaitingRoom(GroupHunt hunt)
        : base(Guid.NewGuid())
    {
        HuntId = hunt.Id;
        MeetingPoint = hunt.Location
            ?? throw new DomainException("A waiting room opens only for a group hunt with a meeting point.");
        MinGroupSize = hunt.MinGroupSize;
        MaxGroupSize = hunt.MaxGroupSize;
    }

    // An explorer who comes back enters as a new waiter, at the end of the line (P7).
    public WaitingRoomOutcome Join(Guid touristId, DateTime now)
    {
        _waiters.RemoveAll(waiter => waiter.TouristId == touristId);
        _waiters.Add(new Waiter(touristId, now));
        return CheckFormation(now);
    }

    // A waiter who is not counted has already left by P4 and comes back only by joining again. A
    // signal from outside the circle around the meeting point makes the waiter leave at once (P4).
    public WaitingRoomOutcome Signal(Guid touristId, Location position, DateTime now)
    {
        var waiter = FindCounted(touristId, now)
            ?? throw new DomainException("Only an explorer waiting in the waiting room can signal.");

        if (Challenge.IsWithinRadius(MeetingPoint, GroupHunt.ActivationRadius, position))
        {
            waiter.RecordSignal(now);
        }
        else
        {
            _waiters.Remove(waiter);
        }
        return CheckFormation(now);
    }

    // An explorer who is not in the room is already out, so nothing changes. A waiter who leaves may
    // take the room below the smallest group, which cancels the deadline (P6).
    public WaitingRoomOutcome Leave(Guid touristId, DateTime now)
    {
        _waiters.RemoveAll(waiter => waiter.TouristId == touristId);
        return CheckFormation(now);
    }

    // P9
    public int CountWaiting(DateTime now)
    {
        return _waiters.Count(waiter => waiter.IsCounted(now));
    }

    public bool IsCounted(Guid touristId, DateTime now)
    {
        return FindCounted(touristId, now) is not null;
    }

    // Everyone leaves and no deadline runs, for a hunt that no longer accepts players.
    public void Close()
    {
        _waiters.Clear();
        FormationDeadline = null;
    }

    // A hunt that no longer accepts players closes its room and forms no group. Otherwise does
    // nothing before the deadline or while none runs, so a repeated or late run is harmless; after
    // it, forms the group from the waiters counted now, or, when too few are counted, clears the
    // deadline, which starts again once the smallest group is counted (P6, P7).
    public WaitingRoomOutcome FormGroupAtDeadline(bool huntAcceptsPlayers, DateTime now)
    {
        if (!huntAcceptsPlayers)
        {
            Close();
            return WaitingRoomOutcome.Nothing;
        }
        if (FormationDeadline is null || now < FormationDeadline)
        {
            return WaitingRoomOutcome.Nothing;
        }

        var counted = CountedInJoinOrder(now);
        if (counted.Count < MinGroupSize)
        {
            FormationDeadline = null;
            return WaitingRoomOutcome.Nothing;
        }
        return FormGroup(counted);
    }

    // P5, P6: a deadline runs only while the smallest group is counted, so one that started for
    // waiters who are gone cannot form a group of those who came just before it expires.
    private WaitingRoomOutcome CheckFormation(DateTime now)
    {
        var counted = CountedInJoinOrder(now);
        if (counted.Count >= MaxGroupSize)
        {
            return FormGroup(counted);
        }
        if (counted.Count < MinGroupSize && FormationDeadline is not null)
        {
            FormationDeadline = null;
            return WaitingRoomOutcome.DeadlineCancelled;
        }
        if (counted.Count >= MinGroupSize && FormationDeadline is null)
        {
            FormationDeadline = now + FormationTimeout;
            return WaitingRoomOutcome.DeadlineStarted(FormationDeadline.Value);
        }
        return WaitingRoomOutcome.Nothing;
    }

    // The first counted waiters by joining, up to the largest group, leave the room as the group;
    // the others stay (P7).
    private WaitingRoomOutcome FormGroup(List<Waiter> counted)
    {
        var members = counted.Take(MaxGroupSize).ToList();
        foreach (var member in members)
        {
            _waiters.Remove(member);
        }
        FormationDeadline = null;
        return WaitingRoomOutcome.GroupOf(members.Select(member => member.TouristId).ToList());
    }

    private List<Waiter> CountedInJoinOrder(DateTime now)
    {
        return Waiters.Where(waiter => waiter.IsCounted(now)).ToList();
    }

    private Waiter? FindCounted(Guid touristId, DateTime now)
    {
        return _waiters.FirstOrDefault(waiter => waiter.TouristId == touristId && waiter.IsCounted(now));
    }
}
