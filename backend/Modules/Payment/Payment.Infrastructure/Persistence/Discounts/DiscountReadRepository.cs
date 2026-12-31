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
        // Nested JSON collections lose their order when projected in a query over many rows,
        // so the tiers are read as stored and mapped to DTOs after the query.
        var discounts = await owned
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(discount => new
            {
                discount.Id,
                Products = _dbContext.Products
                    .Where(product => discount.ProductIds.Contains(product.Id))
                    .OrderBy(product => product.Name)
                    .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price))
                    .ToList(),
                discount.Percentage,
                discount.Tiers,
                discount.Period.Start,
                discount.Period.End,
                Status = discount.IsEndedEarly || discount.Period.End < today
                    ? DiscountStatus.Ended
                    : today < discount.Period.Start
                        ? DiscountStatus.Scheduled
                        : DiscountStatus.Active
            })
            .ToListAsync();

        var items = discounts
            .Select(discount => new DiscountDto(
                discount.Id,
                discount.Products,
                discount.Percentage,
                DiscountTiersDto.From(discount.Tiers),
                discount.Start,
                discount.End,
                discount.Status))
            .ToList();

        return new PageResult<DiscountDto>(items, totalCount);
    }
}
