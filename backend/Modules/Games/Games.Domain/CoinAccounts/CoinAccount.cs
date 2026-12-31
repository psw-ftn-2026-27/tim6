using Games.Domain.ExplorerExperiences;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Games.Domain.CoinAccounts;

// The game coins of one tourist. The balance is not stored but derived from the changes, so the two
// can never disagree (P7). The account cannot reach the tourist's total XP (P6).
public sealed class CoinAccount : AggregateRoot
{
    private readonly List<CoinChange> _changes = [];

    public Guid TouristId { get; private set; }
    // Raised with every change. Changes are only added, so without it two requests that loaded the same
    // account at the same moment would both be saved.
    public int Version { get; private set; }
    public IReadOnlyList<CoinChange> Changes => _changes;

    private CoinAccount() { }

    // A tourist who earned XP before coins were introduced starts with as many coins (P4). No moment
    // belongs to that change, so it has no time.
    public CoinAccount(Guid touristId, int startingXp)
        : base(Guid.NewGuid())
    {
        if (startingXp < 0)
        {
            throw new DomainException("Game coins cannot start from a negative amount.");
        }

        TouristId = touristId;
        Record(startingXp, new CoinReason(CoinReasonKind.StartingBalance, null), null);
    }

    // The award decides how many coins it brings (P1); an award without coins leaves no change.
    public void Earn(XpAward award, CoinReason reason, DateTime moment)
    {
        Record(award.Coins, reason, moment);
    }

    // The balance never goes below zero, and a rejected spending leaves no change (P3 and P4 of playing
    // stories).
    public void Spend(int amount, CoinReason reason, DateTime moment)
    {
        if (amount <= 0)
        {
            throw new DomainException("Only a positive amount of coins can be spent.");
        }
        var balance = Balance();
        if (balance < amount)
        {
            throw new DomainException($"You need {amount - balance} more coins.");
        }

        Record(-amount, reason, moment);
    }

    public int Balance()
    {
        return _changes.Sum(change => change.Amount);
    }

    private void Record(int amount, CoinReason reason, DateTime? occurredAt)
    {
        if (amount == 0)
        {
            return;
        }

        _changes.Add(new CoinChange(amount, reason, occurredAt));
        Version++;
    }
}
