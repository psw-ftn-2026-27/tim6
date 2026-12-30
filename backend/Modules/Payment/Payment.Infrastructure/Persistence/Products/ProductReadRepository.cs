using Microsoft.EntityFrameworkCore;
using Payment.Application.Catalog;
using Payment.Application.GroupPriceAuthoring;
using Payment.Application.Products;
using Payment.Domain.Products;
using Shared.Domain;

namespace Payment.Infrastructure.Persistence.Products;

internal sealed class ProductReadRepository : IProductReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public ProductReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<ProductDto>> GetOwnedAsync(Guid ownerId)
    {
        return _dbContext.Products
            .Where(product => product.OwnerId == ownerId)
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price))
            .ToListAsync();
    }

    public Task<List<ProductDto>> GetOwnedInOfferAsync(Guid ownerId)
    {
        return _dbContext.Products
            .Where(product => product.OwnerId == ownerId && product.IsInOffer)
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price))
            .ToListAsync();
    }

    public Task<List<ProductDto>> GetOwnedInOfferWithoutSalesAsync(Guid ownerId)
    {
        return _dbContext.Products
            .Where(product => product.OwnerId == ownerId
                && product.IsInOffer
                && !_dbContext.PurchaseTokens.Any(token => token.OwnerId == ownerId && token.EntityId == product.EntityId))
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price))
            .ToListAsync();
    }

    public Task<List<ProductDto>> GetOwnedInOfferWithoutGroupPriceAsync(Guid ownerId)
    {
        return _dbContext.Products
            .Where(product => product.OwnerId == ownerId && product.IsInOffer && product.GroupPriceScale == null)
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price))
            .ToListAsync();
    }

    public async Task<List<ProductGroupPricesDto>> GetOwnedWithGroupPriceAsync(Guid ownerId)
    {
        // Nested JSON collections lose their order when projected in a query over many rows,
        // so the scale is read as stored and mapped to DTOs after the query.
        var products = await _dbContext.Products
            .AsNoTracking()
            .Where(product => product.OwnerId == ownerId && product.GroupPriceScale != null)
            .OrderBy(product => product.Name)
            .ThenBy(product => product.Id)
            .Select(product => new { product.Id, product.Name, product.GroupPriceScale })
            .ToListAsync();

        return products
            .Select(product => new ProductGroupPricesDto(
                product.Id,
                product.Name,
                product.GroupPriceScale!.Tiers
                    .Select(tier => new GroupPriceTierDto(tier.MinParticipants, tier.Percentage))
                    .ToList()))
            .ToList();
    }

    public async Task<PageResult<OfferProductDto>> GetInOfferPageAsync(
        DateOnly today,
        bool onlyDiscounted,
        bool orderByDiscount,
        int page,
        int pageSize)
    {
        // A discount is active when its period covers today and it was not ended early,
        // the same condition Discount.StatusOn uses. The valid tier is chosen as in DiscountTiers:
        // each tier has a lower percentage than the previous one, so the tiers up to a given one are
        // those with at least its percentage, and the first tier with a free seat has the highest one.
        var inOffer = _dbContext.Products
            .AsNoTracking()
            .Where(product => product.IsInOffer)
            .Select(product => new
            {
                product.Id,
                product.EntityId,
                product.Name,
                product.Price,
                product.GroupPriceScale,
                DiscountPercentage = _dbContext.Discounts
                    .Where(discount => discount.ProductIds.Contains(product.Id)
                        && !discount.IsEndedEarly
                        && discount.Period.Start <= today
                        && today <= discount.Period.End)
                    .Select(discount => discount.Percentage
                        ?? discount.Tiers!.Items
                            .Where(tier => discount.Tiers.Items
                                .Where(other => other.Percentage >= tier.Percentage)
                                .Sum(other => other.BuyerCount)
                                > discount.TakenSeats.Count(seat => seat.ProductId == product.Id))
                            .Max(tier => (int?)tier.Percentage)
                        ?? discount.Tiers!.RemainingPercentage)
                    .Max(percentage => (int?)percentage),
                // A tiered discount does not apply to a group purchase, as in CartCheckout.CalculateGroupPrice.
                GroupDiscountPercentage = _dbContext.Discounts
                    .Where(discount => discount.ProductIds.Contains(product.Id)
                        && !discount.IsEndedEarly
                        && discount.Period.Start <= today
                        && today <= discount.Period.End)
                    .Max(discount => discount.Percentage)
            });

        if (onlyDiscounted)
        {
            inOffer = inOffer.Where(product => product.DiscountPercentage != null);
        }

        var ordered = orderByDiscount
            ? inOffer
                .OrderBy(product => product.DiscountPercentage == null)
                .ThenByDescending(product => product.DiscountPercentage)
                .ThenBy(product => product.Name)
                .ThenBy(product => product.Id)
            : inOffer
                .OrderBy(product => product.Name)
                .ThenBy(product => product.Id);

        var totalCount = await ordered.CountAsync();
        var products = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(product => new
            {
                product.Id,
                product.EntityId,
                product.Name,
                product.Price,
                DiscountedPrice = product.Price * (100 - product.DiscountPercentage) / 100,
                product.DiscountPercentage,
                PriceBeforeGroupScale = product.Price * (100 - (product.GroupDiscountPercentage ?? 0)) / 100,
                product.GroupPriceScale
            })
            .ToListAsync();

        // The price per person is computed by the domain, so it is added after the query.
        var items = products
            .Select(product => new OfferProductDto(
                product.Id,
                product.EntityId,
                product.Name,
                product.Price,
                product.DiscountedPrice,
                product.DiscountPercentage,
                GetGroupPrices(product.GroupPriceScale, product.Price, product.PriceBeforeGroupScale)))
            .ToList();

        return new PageResult<OfferProductDto>(items, totalCount);
    }

    public Task<int?> GetPriceByEntityIdAsync(Guid entityId)
    {
        return _dbContext.Products
            .Where(product => product.EntityId == entityId)
            .Select(product => (int?)product.Price)
            .FirstOrDefaultAsync();
    }

    private static List<OfferGroupPriceDto> GetGroupPrices(GroupPriceScale? scale, int regularPrice, int currentPrice)
    {
        if (scale is null)
        {
            return [];
        }

        return scale.Tiers
            .Select(tier => new OfferGroupPriceDto(
                tier.MinParticipants,
                scale.PricePerPersonFor(regularPrice, currentPrice, tier.MinParticipants)))
            .ToList();
    }
}
