using Payment.Application.Purchase;
using Payment.Application.SalesOverview;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenReadRepository
{
    Task<List<PurchaseDto>> GetByUserIdAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid entityId);
    Task<List<ProductSalesDto>> GetProductSalesByOwnerAsync(Guid ownerId);
    Task<int> CountBuyersByOwnerAsync(Guid ownerId);
}
