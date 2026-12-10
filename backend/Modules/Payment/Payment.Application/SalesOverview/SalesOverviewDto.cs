using Payment.Application.Products;

namespace Payment.Application.SalesOverview;

public sealed record SalesOverviewDto(
    int TotalEarnings,
    int BuyerCount,
    List<SoldProductDto> BestSellers,
    List<SoldProductDto> SoldProducts,
    List<ProductDto> UnsoldProducts);
