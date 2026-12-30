using Microsoft.EntityFrameworkCore;
using Payment.Application.PurchaseTokens;
using Payment.Domain.PurchaseTokens;

namespace Payment.Infrastructure.Persistence.PurchaseTokens;

internal sealed class PurchaseTokenRepository : IPurchaseTokenRepository
{
    private readonly PaymentDbContext _dbContext;

    public PurchaseTokenRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<PurchaseToken>> GetByUserIdAsync(Guid userId)
    {
        return _dbContext.PurchaseTokens.Where(token => token.UserId == userId).ToListAsync();
    }

    public Task<List<PurchaseToken>> GetByUserIdsAndEntityIdAsync(IReadOnlyCollection<Guid> userIds, Guid entityId)
    {
        var userIdList = userIds.ToList();
        return _dbContext.PurchaseTokens
            .Where(token => userIdList.Contains(token.UserId) && token.EntityId == entityId)
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(Guid userId, Guid entityId)
    {
        return _dbContext.PurchaseTokens.AnyAsync(token => token.UserId == userId && token.EntityId == entityId);
    }

    public void Add(PurchaseToken token)
    {
        _dbContext.PurchaseTokens.Add(token);
    }
}
