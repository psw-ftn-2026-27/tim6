using Payment.Domain.PurchaseTokens;

namespace Payment.Application.PurchaseTokens;

public interface IPurchaseTokenRepository
{
    Task<List<PurchaseToken>> GetByUserIdAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid entityId);
    void Add(PurchaseToken token);
}
