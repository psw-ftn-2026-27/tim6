using Shared.Domain;

namespace Payment.Domain.Discounts;

public sealed class TakenSeat : Entity
{
    public Guid ProductId { get; private set; }
    public int Number { get; private set; }

    private TakenSeat() { }

    internal TakenSeat(Guid productId, int number) : base(Guid.NewGuid())
    {
        ProductId = productId;
        Number = number;
    }
}
