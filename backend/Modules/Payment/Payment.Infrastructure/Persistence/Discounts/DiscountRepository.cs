using Microsoft.EntityFrameworkCore;
using Payment.Application.Discounts;
using Payment.Domain.Discounts;

namespace Payment.Infrastructure.Persistence.Discounts;

internal sealed class DiscountRepository : IDiscountRepository
{
    private readonly PaymentDbContext _dbContext;

    public DiscountRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Discount?> GetByIdAsync(Guid id)
    {
        return _dbContext.Discounts.FirstOrDefaultAsync(discount => discount.Id == id);
    }

    public Task<List<Discount>> GetByAnyProductAsync(IReadOnlyCollection<Guid> productIds)
    {
        var ids = productIds.ToList();
        return _dbContext.Discounts
            .Where(discount => discount.ProductIds.Any(productId => ids.Contains(productId)))
            .ToListAsync();
    }

    public void Add(Discount discount)
    {
        _dbContext.Discounts.Add(discount);
    }

    public void Remove(Discount discount)
    {
        _dbContext.Discounts.Remove(discount);
    }
}
