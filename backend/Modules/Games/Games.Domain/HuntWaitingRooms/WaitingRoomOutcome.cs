namespace Games.Domain.HuntWaitingRooms;

// What a change of a waiting room caused: the members of a group that formed, in the order they
// joined, or none; and the formation deadline when the change started one.
public sealed record WaitingRoomOutcome(IReadOnlyList<Guid> Members, DateTime? StartedDeadline)
{
    public static readonly WaitingRoomOutcome Nothing = new([], null);

    public bool GroupFormed => Members.Count > 0;

    public static WaitingRoomOutcome GroupOf(IReadOnlyList<Guid> members) => new(members, null);

    public static WaitingRoomOutcome DeadlineStarted(DateTime deadline) => new([], deadline);
}
