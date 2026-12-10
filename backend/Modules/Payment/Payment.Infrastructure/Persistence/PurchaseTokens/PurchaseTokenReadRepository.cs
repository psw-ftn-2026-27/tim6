using Microsoft.EntityFrameworkCore;
using Payment.Application.Purchase;
using Payment.Application.PurchaseTokens;

namespace Payment.Infrastructure.Persistence.PurchaseTokens;

internal sealed class PurchaseTokenReadRepository : IPurchaseTokenReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public PurchaseTokenReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<PurchaseDto>> GetByUserIdAsync(Guid userId)
    {
        return _dbContext.PurchaseTokens
            .Where(token => token.UserId == userId)
            .OrderByDescending(token => token.PurchasedAt)
            .Select(token => new PurchaseDto(token.Id, token.EntityId, token.Name, token.PurchasedAt))
            .ToListAsync();
    }

    public Task<bool> ExistsAsync(Guid userId, Guid entityId)
    {
        return _dbContext.PurchaseTokens.AnyAsync(token => token.UserId == userId && token.EntityId == entityId);
    }

    // Both days are included: the count runs from the start of the first day to the start of the day after the last.
    public Task<int> CountByEntityIdAsync(Guid entityId, DateOnly firstDay, DateOnly lastDay)
    {
        var from = firstDay.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var until = lastDay.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        return _dbContext.PurchaseTokens.CountAsync(token =>
            token.EntityId == entityId && token.PurchasedAt >= from && token.PurchasedAt < until);
    }
}
