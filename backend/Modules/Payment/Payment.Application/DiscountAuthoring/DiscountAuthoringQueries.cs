using Payment.Application.Discounts;
using Payment.Application.Products;
using Payment.Application.PurchaseTokens;
using Payment.Domain.Discounts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Application.DiscountAuthoring;

public sealed class DiscountAuthoringQueries
{
    private readonly IDiscountReadRepository _discountReadRepository;
    private readonly IProductReadRepository _productReadRepository;
    private readonly IDiscountRepository _discountRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPurchaseTokenReadRepository _purchaseTokenReadRepository;

    public DiscountAuthoringQueries(
        IDiscountReadRepository discountReadRepository,
        IProductReadRepository productReadRepository,
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        IPurchaseTokenReadRepository purchaseTokenReadRepository)
    {
        _discountReadRepository = discountReadRepository;
        _productReadRepository = productReadRepository;
        _discountRepository = discountRepository;
        _productRepository = productRepository;
        _purchaseTokenReadRepository = purchaseTokenReadRepository;
    }

    public Task<PageResult<DiscountDto>> GetMyDiscountsAsync(Guid ownerId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _discountReadRepository.GetOwnedPageAsync(ownerId, Today(), page, pageSize);
    }

    public Task<List<ProductDto>> GetMyProductsInOfferAsync(Guid ownerId)
    {
        return _productReadRepository.GetOwnedInOfferAsync(ownerId);
    }

    public async Task<DiscountReportDto> GetDiscountReportAsync(Guid ownerId, Guid discountId)
    {
        var discount = await GetOwnedDiscountAsync(ownerId, discountId);
        discount.EnsureCanBeReported(Today());
        var period = discount.Period;
        var precedingPeriod = period.Preceding();
        var products = await _productRepository.GetByIdsAsync(discount.ProductIds.ToList());

        var rows = new List<ProductSalesDto>();
        foreach (var product in products.OrderBy(product => product.Name))
        {
            var salesDuring = await _purchaseTokenReadRepository.CountByEntityIdAsync(
                product.EntityId, period.Start, period.End);
            var salesBefore = await _purchaseTokenReadRepository.CountByEntityIdAsync(
                product.EntityId, precedingPeriod.Start, precedingPeriod.End);
            rows.Add(new ProductSalesDto(
                product.Id,
                product.Name,
                salesDuring,
                salesBefore,
                !product.WasInOfferThroughout(precedingPeriod)));
        }

        return new DiscountReportDto(
            discount.Percentage,
            DiscountTiersDto.From(discount.Tiers),
            period.Start,
            period.End,
            precedingPeriod.Start,
            precedingPeriod.End,
            rows);
    }

    private async Task<Discount> GetOwnedDiscountAsync(Guid ownerId, Guid discountId)
    {
        var discount = await _discountRepository.GetByIdAsync(discountId);
        if (discount is null || discount.OwnerId != ownerId)
        {
            throw new NotFoundException($"Discount {discountId} does not exist.");
        }
        return discount;
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
