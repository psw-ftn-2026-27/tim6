using Payment.Domain.Wallets;

namespace Payment.Application.Wallets;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(Guid id);
    Task<Wallet?> GetByUserIdAsync(Guid userId);
    Task<List<Wallet>> GetByUserIdsAsync(IReadOnlyList<Guid> userIds);
    void Add(Wallet wallet);
}
