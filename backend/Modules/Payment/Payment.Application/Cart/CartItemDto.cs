namespace Payment.Application.Cart;

public sealed record CartItemDto(
    Guid EntityId,
    string Name,
    int PriceWhenAdded,
    int Price,
    bool IsPriceChanged,
    bool IsAvailable,
    int CouponDiscount,
    int PriceAfterCoupon,
    int? TierPercentage,
    int? RemainingSeats);
