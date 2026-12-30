using Microsoft.EntityFrameworkCore;
using Payment.Application.GroupPurchases;
using Payment.Application.GroupPurchasing;
using Payment.Domain.GroupPurchases;

namespace Payment.Infrastructure.Persistence.GroupPurchases;

internal sealed class GroupPurchaseReadRepository : IGroupPurchaseReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public GroupPurchaseReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // The organizer is a participant too, so one condition covers opened and joined purchases.
    public Task<List<GroupPurchaseSummaryDto>> GetByParticipantAsync(Guid userId, DateTime now)
    {
        return _dbContext.GroupPurchases
            .Where(groupPurchase => groupPurchase.Participants.Any(participant => participant.UserId == userId))
            .Join(
                _dbContext.Products,
                groupPurchase => groupPurchase.ProductId,
                product => product.Id,
                (groupPurchase, product) => new { GroupPurchase = groupPurchase, product.Name })
            .OrderByDescending(row => row.GroupPurchase.Deadline)
            .Select(row => new GroupPurchaseSummaryDto(
                row.GroupPurchase.Id,
                row.Name,
                row.GroupPurchase.Deadline,
                row.GroupPurchase.IsCompleted
                    ? GroupPurchaseStatus.Completed
                    : now > row.GroupPurchase.Deadline
                        ? GroupPurchaseStatus.Expired
                        : GroupPurchaseStatus.Open,
                row.GroupPurchase.OrganizerId == userId))
            .ToListAsync();
    }
}
