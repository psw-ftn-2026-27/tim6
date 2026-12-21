using Microsoft.EntityFrameworkCore;
using Payment.Application.Wallets;
using Payment.Domain.Wallets;

namespace Payment.Infrastructure.Persistence.Wallets;

internal sealed class WalletRepository : IWalletRepository
{
    private readonly PaymentDbContext _dbContext;

    public WalletRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Wallet?> GetByIdAsync(Guid id)
    {
        return _dbContext.Wallets.FirstOrDefaultAsync(wallet => wallet.Id == id);
    }

    public Task<Wallet?> GetByUserIdAsync(Guid userId)
    {
        return _dbContext.Wallets.FirstOrDefaultAsync(wallet => wallet.UserId == userId);
    }

    public Task<List<Wallet>> GetByUserIdsAsync(IReadOnlyList<Guid> userIds)
    {
        return _dbContext.Wallets.Where(wallet => userIds.Contains(wallet.UserId)).ToListAsync();
    }

    public void Add(Wallet wallet)
    {
        _dbContext.Wallets.Add(wallet);
    }
}
