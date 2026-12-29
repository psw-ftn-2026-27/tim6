namespace Payment.Application.Carts;

public interface ICartRepository
{
    Task<Payment.Domain.Carts.Cart?> GetByUserIdAsync(Guid userId);
    Task<List<Payment.Domain.Carts.Cart>> GetWithAnyEntityAsync(IReadOnlyCollection<Guid> entityIds);
    void Add(Payment.Domain.Carts.Cart cart);
}
