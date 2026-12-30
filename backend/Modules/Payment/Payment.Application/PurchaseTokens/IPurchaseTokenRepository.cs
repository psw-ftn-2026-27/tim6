using Payment.Domain.PurchaseTokens;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenRepository
{
    Task<List<PurchaseToken>> GetByUserIdAsync(Guid userId);
    Task<List<PurchaseToken>> GetByUserIdsAndEntityIdAsync(IReadOnlyCollection<Guid> userIds, Guid entityId);
    Task<bool> ExistsAsync(Guid userId, Guid entityId);
    void Add(PurchaseToken token);
}
