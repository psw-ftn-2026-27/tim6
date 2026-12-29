namespace Games.Domain.HuntWaitingRooms;

// What a change of a waiting room caused: the members of a group that formed, in the order they
// joined, or none; the formation deadline when the change started one; and whether the change
// cancelled the running deadline.
public sealed record WaitingRoomOutcome(IReadOnlyList<Guid> Members, DateTime? StartedDeadline, bool CancelledDeadline)
{
    public static readonly WaitingRoomOutcome Nothing = new([], null, false);

    public static readonly WaitingRoomOutcome DeadlineCancelled = new([], null, true);

    public bool GroupFormed => Members.Count > 0;

    public static WaitingRoomOutcome GroupOf(IReadOnlyList<Guid> members) => new(members, null, false);

    public static WaitingRoomOutcome DeadlineStarted(DateTime deadline) => new([], deadline, false);
}
