using Payment.Application.Products;
using Payment.Domain.Discounts;

namespace Payment.Application.DiscountAuthoring;

public sealed record DiscountDto(
    Guid Id,
    List<ProductDto> Products,
    int? Percentage,
    DiscountTiersDto? Tiers,
    DateOnly Start,
    DateOnly End,
    DiscountStatus Status);
