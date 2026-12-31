namespace Payment.Application.Catalog;

public sealed record OfferProductDto(
    Guid Id,
    Guid EntityId,
    string Name,
    int Price,
    int? DiscountedPrice,
    int? DiscountPercentage,
    List<OfferGroupPriceDto> GroupPrices);
