using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Domain.Discounts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Application.Catalog;

public sealed class CatalogQueries
{
    private readonly IProductReadRepository _productReadRepository;
    private readonly IProductRepository _productRepository;
    private readonly IDiscountRepository _discountRepository;

    public CatalogQueries(
        IProductReadRepository productReadRepository,
        IProductRepository productRepository,
        IDiscountRepository discountRepository)
    {
        _productReadRepository = productReadRepository;
        _productRepository = productRepository;
        _discountRepository = discountRepository;
    }

    public Task<PageResult<OfferProductDto>> GetOfferAsync(
        int page,
        int pageSize,
        bool onlyDiscounted,
        bool orderByDiscount)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _productReadRepository.GetInOfferPageAsync(Today(), onlyDiscounted, orderByDiscount, page, pageSize);
    }

    public async Task<int> GetPriceAsync(Guid entityId)
    {
        var price = await _productReadRepository.GetPriceByEntityIdAsync(entityId);
        if (price is null)
        {
            throw new NotFoundException($"Product for entity {entityId} does not exist.");
        }

        return price.Value;
    }

    public async Task<Dictionary<Guid, int>> GetCurrentPricesAsync(IEnumerable<Guid> entityIds)
    {
        var products = await _productRepository.GetByEntityIdsAsync(entityIds.ToList());
        var discounts = await _discountRepository.GetByAnyProductAsync(products.Select(product => product.Id).ToList());

        var today = Today();
        var activeDiscounts = discounts
            .Where(discount => discount.StatusOn(today) == DiscountStatus.Active)
            .ToList();

        return products.ToDictionary(
            product => product.EntityId,
            product => activeDiscounts
                .FirstOrDefault(discount => discount.ProductIds.Contains(product.Id))
                ?.PriceFor(product.Id, product.Price) ?? product.Price);
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
