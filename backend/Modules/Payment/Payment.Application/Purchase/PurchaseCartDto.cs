namespace Payment.Application.Purchase;

// The price of each cart item the buyer saw, before the coupon, by the item's EntityId.
public sealed record PurchaseCartDto(Dictionary<Guid, int> SeenPrices);
