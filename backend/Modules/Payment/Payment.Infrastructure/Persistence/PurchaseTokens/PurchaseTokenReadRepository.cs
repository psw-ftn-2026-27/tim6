using Microsoft.EntityFrameworkCore;
using Payment.Application.Purchase;
using Payment.Application.PurchaseTokens;
using Payment.Application.SalesOverview;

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

    public Task<List<ProductSalesDto>> GetProductSalesByOwnerAsync(Guid ownerId)
    {
        return _dbContext.PurchaseTokens
            .Where(token => token.OwnerId == ownerId)
            .GroupBy(token => token.EntityId)
            .Select(sales => new
            {
                EntityId = sales.Key,
                SaleCount = sales.Count(),
                Earnings = sales.Sum(token => token.PriceAfterCoupon)
            })
            .Join(
                _dbContext.Products,
                sales => sales.EntityId,
                product => product.EntityId,
                (sales, product) => new { sales.EntityId, product.Name, sales.SaleCount, sales.Earnings })
            .OrderByDescending(sales => sales.SaleCount)
            .ThenBy(sales => sales.Name)
            .ThenBy(sales => sales.EntityId)
            .Select(sales => new ProductSalesDto(sales.EntityId, sales.Name, sales.SaleCount, sales.Earnings))
            .ToListAsync();
    }

    public Task<int> CountBuyersByOwnerAsync(Guid ownerId)
    {
        return _dbContext.PurchaseTokens
            .Where(token => token.OwnerId == ownerId)
            .Select(token => token.UserId)
            .Distinct()
            .CountAsync();
    }
}
