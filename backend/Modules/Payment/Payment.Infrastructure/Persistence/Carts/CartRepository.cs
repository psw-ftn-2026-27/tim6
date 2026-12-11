using Microsoft.EntityFrameworkCore;
using Payment.Application.Carts;
using Payment.Domain.Carts;

namespace Payment.Infrastructure.Persistence.Carts;

internal sealed class CartRepository : ICartRepository
{
    private readonly PaymentDbContext _dbContext;

    public CartRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Cart?> GetByUserIdAsync(Guid userId)
    {
        return _dbContext.Carts.FirstOrDefaultAsync(cart => cart.UserId == userId);
    }

    public Task<List<Cart>> GetWithAnyEntityAsync(IReadOnlyCollection<Guid> entityIds)
    {
        var ids = entityIds.ToList();
        return _dbContext.Carts
            .Where(cart => cart.Items.Any(item => ids.Contains(item.EntityId)))
            .ToListAsync();
    }

    public void Add(Cart cart)
    {
        _dbContext.Carts.Add(cart);
    }
}
