using Shared.Domain;

namespace Games.Domain.CoinAccounts;

// One change of a coin account, with a signed amount. Two changes with the same amount and reason are
// two events. A change is never edited after it is recorded.
public sealed class CoinChange : Entity
{
    public int Amount { get; private set; }
    public CoinReason Reason { get; private set; } = null!;
    // Missing only for the starting balance.
    public DateTime? OccurredAt { get; private set; }

    private CoinChange() { }

    internal CoinChange(int amount, CoinReason reason, DateTime? occurredAt)
        : base(Guid.NewGuid())
    {
        Amount = amount;
        Reason = reason;
        OccurredAt = occurredAt;
    }
}
