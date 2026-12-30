using Microsoft.EntityFrameworkCore;
using Payment.Application.GroupPurchases;
using Payment.Domain.GroupPurchases;

namespace Payment.Infrastructure.Persistence.GroupPurchases;

internal sealed class GroupPurchaseRepository : IGroupPurchaseRepository
{
    private readonly PaymentDbContext _dbContext;

    public GroupPurchaseRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<GroupPurchase?> GetByIdAsync(Guid id)
    {
        return _dbContext.GroupPurchases.FirstOrDefaultAsync(groupPurchase => groupPurchase.Id == id);
    }

    public void Add(GroupPurchase groupPurchase)
    {
        _dbContext.GroupPurchases.Add(groupPurchase);
    }
}
