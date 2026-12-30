using Shared.Domain;

namespace Social.Domain.Trips;

public sealed class TripMember : Entity
{
    public Guid UserId { get; private set; }

    private TripMember() { }

    public TripMember(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }
}
