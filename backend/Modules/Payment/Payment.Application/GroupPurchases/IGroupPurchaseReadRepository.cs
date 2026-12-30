using Payment.Application.GroupPurchasing;

namespace Payment.Application.GroupPurchases;

public interface IGroupPurchaseReadRepository
{
    Task<List<GroupPurchaseSummaryDto>> GetByParticipantAsync(Guid userId, DateTime now);
}
