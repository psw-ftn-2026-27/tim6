using Microsoft.EntityFrameworkCore;
using Payment.Application.DiscountAuthoring;
using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Domain.Discounts;
using Shared.Domain;

namespace Payment.Infrastructure.Persistence.Discounts;

internal sealed class DiscountReadRepository : IDiscountReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public DiscountReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PageResult<DiscountDto>> GetOwnedPageAsync(Guid ownerId, DateOnly today, int page, int pageSize)
    {
        var owned = _dbContext.Discounts
            .Where(discount => discount.OwnerId == ownerId)
            .OrderByDescending(discount => discount.Period.Start)
            .ThenBy(discount => discount.Id);

        var totalCount = await owned.CountAsync();
        var items = await owned
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(discount => new DiscountDto(
                discount.Id,
                _dbContext.Products
                    .Where(product => discount.ProductIds.Contains(product.Id))
                    .OrderBy(product => product.Name)
                    .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price))
                    .ToList(),
                discount.Percentage,
                discount.Period.Start,
                discount.Period.End,
                discount.IsEndedEarly || discount.Period.End < today
                    ? DiscountStatus.Ended
                    : today < discount.Period.Start
                        ? DiscountStatus.Scheduled
                        : DiscountStatus.Active))
            .ToListAsync();

        return new PageResult<DiscountDto>(items, totalCount);
    }
}
