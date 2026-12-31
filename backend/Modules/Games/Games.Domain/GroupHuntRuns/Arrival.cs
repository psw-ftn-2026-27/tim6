namespace Games.Domain.GroupHuntRuns;

// A member's "I'm here" within the radius of the active station. It records the moment, not the
// presence: a member who pressed the button and walked away still counts while it is valid.
public sealed record Arrival
{
    // Two arrivals find a station when they are at most this far apart (P4).
    private static readonly TimeSpan ValidFor = TimeSpan.FromMinutes(5);

    public Guid TouristId { get; private init; }
    public DateTime ArrivedAt { get; private init; }

    private Arrival() { }

    public Arrival(Guid touristId, DateTime arrivedAt)
    {
        TouristId = touristId;
        ArrivedAt = arrivedAt;
    }

    // The only place that holds the five-minute rule, so finding a station and showing who waits
    // cannot drift apart (P4, P6).
    public bool IsValidAt(DateTime now)
    {
        return now - ArrivedAt <= ValidFor;
    }

    public TimeSpan RemainingAt(DateTime now)
    {
        return ArrivedAt + ValidFor - now;
    }
}
