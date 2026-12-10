using Payment.Application.Purchase;
using Payment.Application.SalesOverview;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenReadRepository
{
    Task<List<PurchaseDto>> GetByUserIdAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid entityId);
    Task<List<SoldProductDto>> GetSoldProductsByOwnerAsync(Guid ownerId);
    Task<int> CountBuyersByOwnerAsync(Guid ownerId);
    Task<int> CountByEntityIdAsync(Guid entityId, DateOnly firstDay, DateOnly lastDay);
}
