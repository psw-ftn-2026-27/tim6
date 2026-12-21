using Payment.Domain.Discounts;

namespace Payment.Application.Discounts;

public interface IDiscountRepository
{
    Task<Discount?> GetByIdAsync(Guid id);
    Task<List<Discount>> GetByAnyProductAsync(IReadOnlyCollection<Guid> productIds);
    void Add(Discount discount);
    void Remove(Discount discount);
}
