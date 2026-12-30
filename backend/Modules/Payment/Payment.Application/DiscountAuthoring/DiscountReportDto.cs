namespace Payment.Application.DiscountAuthoring;

public sealed record DiscountReportDto(
    int? Percentage,
    DiscountTiersDto? Tiers,
    DateOnly Start,
    DateOnly End,
    DateOnly PrecedingStart,
    DateOnly PrecedingEnd,
    List<ProductSalesDto> Products);
