using Payment.Application.Products;
using Payment.Application.PurchaseTokens;

namespace Payment.Application.SalesOverview;

public sealed class SalesOverviewQueries
{
    private readonly IPurchaseTokenReadRepository _purchaseTokenReadRepository;
    private readonly IProductReadRepository _productReadRepository;

    public SalesOverviewQueries(
        IPurchaseTokenReadRepository purchaseTokenReadRepository,
        IProductReadRepository productReadRepository)
    {
        _purchaseTokenReadRepository = purchaseTokenReadRepository;
        _productReadRepository = productReadRepository;
    }

    public async Task<SalesOverviewDto> GetMineAsync(Guid ownerId)
    {
        var soldProducts = await _purchaseTokenReadRepository.GetProductSalesByOwnerAsync(ownerId);
        var buyerCount = await _purchaseTokenReadRepository.CountBuyersByOwnerAsync(ownerId);
        var unsoldProducts = await _productReadRepository.GetOwnedInOfferWithoutSalesAsync(ownerId);

        var totalEarnings = soldProducts.Sum(product => product.Earnings);
        var bestSellers = FindBestSellers(soldProducts);

        return new SalesOverviewDto(totalEarnings, buyerCount, bestSellers, soldProducts, unsoldProducts);
    }

    private static List<ProductSalesDto> FindBestSellers(List<ProductSalesDto> soldProducts)
    {
        if (soldProducts.Count == 0) return [];

        var highestSaleCount = soldProducts.Max(product => product.SaleCount);
        return soldProducts.Where(product => product.SaleCount == highestSaleCount).ToList();
    }
}
