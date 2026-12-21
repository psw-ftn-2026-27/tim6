namespace Payment.Domain.Carts;

public sealed record CartItem
{
    public Guid EntityId { get; private init; }
    public string Name { get; private init; }
    public int PriceWhenAdded { get; private init; }
    public int Price { get; private init; }

    public bool IsPriceChanged => Price != PriceWhenAdded;

    private CartItem()
    {
        Name = null!;
    }

    public CartItem(Guid entityId, string name, int price)
    {
        EntityId = entityId;
        Name = name;
        PriceWhenAdded = price;
        Price = price;
    }

    internal CartItem WithPrice(int price)
    {
        return this with { Price = price };
    }
}
