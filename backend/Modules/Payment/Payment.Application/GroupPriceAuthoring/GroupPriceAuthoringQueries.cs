using Payment.Application.Products;

namespace Payment.Application.GroupPriceAuthoring;

public sealed class GroupPriceAuthoringQueries
{
    private readonly IProductReadRepository _productReadRepository;

    public GroupPriceAuthoringQueries(IProductReadRepository productReadRepository)
    {
        _productReadRepository = productReadRepository;
    }

    public Task<List<ProductGroupPricesDto>> GetMyGroupPricesAsync(Guid ownerId)
    {
        return _productReadRepository.GetOwnedWithGroupPriceAsync(ownerId);
    }

    public Task<List<ProductDto>> GetMyProductsWithoutGroupPriceAsync(Guid ownerId)
    {
        return _productReadRepository.GetOwnedInOfferWithoutGroupPriceAsync(ownerId);
    }
}
