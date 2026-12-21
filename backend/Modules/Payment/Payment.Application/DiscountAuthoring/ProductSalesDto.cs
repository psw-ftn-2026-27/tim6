namespace Payment.Application.DiscountAuthoring;

public sealed record ProductSalesDto(
    Guid ProductId,
    string Name,
    int SalesDuringDiscount,
    int SalesBeforeDiscount,
    bool IsComparisonIncomplete);
