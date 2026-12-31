using Payment.Application.Catalog;
using Payment.Application.GroupPriceAuthoring;
using Shared.Domain;

namespace Payment.Application.Products;

public interface IProductReadRepository
{
    Task<List<ProductDto>> GetOwnedAsync(Guid ownerId);
    Task<List<ProductDto>> GetOwnedInOfferAsync(Guid ownerId);
    Task<List<ProductDto>> GetOwnedInOfferWithoutSalesAsync(Guid ownerId);
    Task<List<ProductDto>> GetOwnedInOfferWithoutGroupPriceAsync(Guid ownerId);
    Task<List<ProductGroupPricesDto>> GetOwnedWithGroupPriceAsync(Guid ownerId);
    Task<PageResult<OfferProductDto>> GetInOfferPageAsync(
        DateOnly today,
        bool onlyDiscounted,
        bool orderByDiscount,
        int page,
        int pageSize);
    Task<int?> GetPriceByEntityIdAsync(Guid entityId);
}
