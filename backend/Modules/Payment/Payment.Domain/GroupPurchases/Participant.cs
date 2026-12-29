using Shared.Domain;

namespace Payment.Domain.GroupPurchases;

public sealed class Participant : Entity
{
    public Guid UserId { get; private set; }

    // Empty until the participant joins the purchase.
    public Share? Share { get; private set; }

    private Participant() { }

    internal Participant(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    internal void Contribute(Share share)
    {
        Share = share;
    }
}
