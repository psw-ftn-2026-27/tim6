namespace Games.Domain.TeamOffers;

// A member of the run who pressed "Stay a team", and when.
public sealed record Acceptance
{
    public Guid TouristId { get; private init; }
    public DateTime AcceptedAt { get; private init; }

    private Acceptance() { }

    public Acceptance(Guid touristId, DateTime acceptedAt)
    {
        TouristId = touristId;
        AcceptedAt = acceptedAt;
    }
}
