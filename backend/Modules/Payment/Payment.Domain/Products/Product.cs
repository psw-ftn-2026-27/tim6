using Payment.Domain.Discounts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Products;

public sealed class Product : AggregateRoot
{
    public Guid EntityId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid OwnerId { get; private set; }
    public int Price { get; private set; }
    public bool IsInOffer { get; private set; }

    // Withdrawing, returning, and putting in the offer again never move this day.
    // Products put in the offer before this day was recorded have none.
    public DateOnly? FirstOfferedOn { get; private init; }

    // Null when the product has no group price.
    public GroupPriceScale? GroupPriceScale { get; private set; }

    private Product() { }

    // Kept for products whose first day in the offer is not known, such as the seeds of other modules' tests.
    public Product(Guid entityId, string name, Guid ownerId, int price) : base(Guid.NewGuid())
    {
        EnsureValidPrice(price);

        EntityId = entityId;
        Name = name;
        OwnerId = ownerId;
        Price = price;
        IsInOffer = true;
    }

    public Product(Guid entityId, string name, Guid ownerId, int price, DateOnly today)
        : this(entityId, name, ownerId, price)
    {
        FirstOfferedOn = today;
    }

    public void WithdrawFromOffer()
    {
        IsInOffer = false;
    }

    public void ReturnToOffer()
    {
        IsInOffer = true;
    }

    // Putting an entity in the offer again, for example when the calling module's own save failed
    // after the first call, takes the latest name and price instead of creating a second product.
    public void PutInOfferAgain(string name, int price)
    {
        EnsureValidPrice(price);

        Name = name;
        Price = price;
        IsInOffer = true;
    }

    // A product without a recorded first day is treated as having been in the offer.
    public bool WasInOfferThroughout(DiscountPeriod period)
    {
        return FirstOfferedOn is null || FirstOfferedOn <= period.Start;
    }

    public void SetGroupPriceScale(Guid userId, GroupPriceScale scale)
    {
        EnsureIsOwner(userId);

        GroupPriceScale = scale;
    }

    public void RemoveGroupPriceScale(Guid userId)
    {
        EnsureIsOwner(userId);

        GroupPriceScale = null;
    }

    private void EnsureIsOwner(Guid userId)
    {
        if (userId != OwnerId)
        {
            throw new DomainException("Only the owner of a product can change its group price.");
        }
    }

    private static void EnsureValidPrice(int price)
    {
        if (price < 0)
        {
            throw new DomainException("A product price cannot be less than 0.");
        }
    }
}
