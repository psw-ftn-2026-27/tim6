using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Wallets;

public sealed class SaleIncome : Entity
{
    public int Amount { get; private set; }
    public DateTime ReceivedAt { get; private set; }
    public List<string> ProductNames { get; private set; }

    private SaleIncome()
    {
        ProductNames = null!;
    }

    internal SaleIncome(int amount, List<string> productNames, DateTime receivedAt) : base(Guid.NewGuid())
    {
        if (amount < 1)
        {
            throw new DomainException("A sale income requires an amount of at least 1.");
        }

        Amount = amount;
        ProductNames = productNames;
        ReceivedAt = receivedAt;
    }
}
