namespace Social.Domain.Trips;

public sealed record TripInvitation
{
    public Guid UserId { get; private init; }
    public DateTime SentAt { get; private init; }

    private TripInvitation() { }

    public TripInvitation(Guid userId, DateTime sentAt)
    {
        UserId = userId;
        SentAt = sentAt;
    }
}
