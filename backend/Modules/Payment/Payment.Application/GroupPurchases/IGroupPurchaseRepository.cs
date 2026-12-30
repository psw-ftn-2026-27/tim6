using Payment.Domain.GroupPurchases;

namespace Payment.Application.GroupPurchases;

public interface IGroupPurchaseRepository
{
    Task<GroupPurchase?> GetByIdAsync(Guid id);
    void Add(GroupPurchase groupPurchase);
}
