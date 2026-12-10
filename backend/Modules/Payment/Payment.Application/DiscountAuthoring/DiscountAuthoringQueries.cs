using Payment.Application.Discounts;
using Payment.Application.Products;
using Shared.Domain;

namespace Payment.Application.DiscountAuthoring;

public sealed class DiscountAuthoringQueries
{
    private readonly IDiscountReadRepository _discountReadRepository;
    private readonly IProductReadRepository _productReadRepository;

    public DiscountAuthoringQueries(
        IDiscountReadRepository discountReadRepository,
        IProductReadRepository productReadRepository)
    {
        _discountReadRepository = discountReadRepository;
        _productReadRepository = productReadRepository;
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

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);
}
