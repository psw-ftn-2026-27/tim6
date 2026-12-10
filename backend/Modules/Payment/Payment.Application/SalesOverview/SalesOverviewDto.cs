using Payment.Application.Products;

namespace Payment.Application.SalesOverview;

public sealed record SalesOverviewDto(
    int TotalEarnings,
    int BuyerCount,
    List<ProductSalesDto> BestSellers,
    List<ProductSalesDto> SoldProducts,
    List<ProductDto> UnsoldProducts);
