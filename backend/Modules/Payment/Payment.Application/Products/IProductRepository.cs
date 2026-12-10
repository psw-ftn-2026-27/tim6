using Payment.Domain.Products;

namespace Payment.Application.Products;

public interface IProductRepository
{
    Task<IReadOnlyCollection<Product>> GetByOwnerIdAsync(Guid ownerId);
    Task<Product?> GetByEntityIdAsync(Guid entityId);
    Task<List<Product>> GetByEntityIdsAsync(List<Guid> entityIds);
    Task<List<Product>> GetByIdsAsync(IReadOnlyCollection<Guid> ids);
    void Add(Product product);
}
