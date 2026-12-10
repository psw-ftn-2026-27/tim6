namespace Payment.Application.DiscountAuthoring;

public sealed record DiscountReportDto(
    int Percentage,
    DateOnly Start,
    DateOnly End,
    DateOnly PrecedingStart,
    DateOnly PrecedingEnd,
    List<ProductSalesDto> Products);
