namespace Games.Domain.TeamInvitations;

// What a check of the departure decided: the invitation set off with these members, in the order they
// accepted; it ended without setting off; or nothing changed and it stays as it was.
public sealed record DepartureOutcome(IReadOnlyList<Guid> Members, bool Ended)
{
    public static readonly DepartureOutcome Unchanged = new([], false);

    public static readonly DepartureOutcome EndedWithoutDeparture = new([], true);

    public bool Departed => Members.Count > 0;

    // The invitation no longer waits for answers or its deadline, so its deadline job is not needed.
    public bool Finished => Departed || Ended;

    public static DepartureOutcome DepartedWith(IReadOnlyList<Guid> members) => new(members, false);
}
