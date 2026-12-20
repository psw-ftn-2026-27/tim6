namespace Games.Domain.GroupHuntRuns;

// A station the group found; its photo is read from the hunt by the number (P7).
public sealed record FoundStation
{
    public int Number { get; private init; }
    public DateTime FoundAt { get; private init; }

    private FoundStation() { }

    public FoundStation(int number, DateTime foundAt)
    {
        Number = number;
        FoundAt = foundAt;
    }
}
