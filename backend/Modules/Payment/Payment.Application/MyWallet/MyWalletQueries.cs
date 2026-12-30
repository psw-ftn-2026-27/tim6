using Payment.Application.PurchaseTokens;
using Payment.Application.Wallets;
using Shared.Domain.Exceptions;

namespace Payment.Application.MyWallet;

public sealed class MyWalletQueries
{
    private readonly IWalletReadRepository _walletReadRepository;
    private readonly IWalletRepository _walletRepository;
    private readonly IPurchaseTokenRepository _purchaseTokenRepository;

    public MyWalletQueries(
        IWalletReadRepository walletReadRepository,
        IWalletRepository walletRepository,
        IPurchaseTokenRepository purchaseTokenRepository)
    {
        _walletReadRepository = walletReadRepository;
        _walletRepository = walletRepository;
        _purchaseTokenRepository = purchaseTokenRepository;
    }

    public async Task<WalletDto> GetAsync(Guid userId)
    {
        var wallet = await _walletRepository.GetByUserIdAsync(userId);
        if (wallet is null)
        {
            throw new NotFoundException($"User {userId} has no wallet.");
        }

        var transactions = await _walletReadRepository.GetTransactionsAsync(wallet.Id);
        var payments = await _walletReadRepository.GetPaymentsAsync(wallet.Id);
        var saleIncomes = await _walletReadRepository.GetSaleIncomesAsync(wallet.Id);

        var tokens = await _purchaseTokenRepository.GetByUserIdAsync(userId);
        var totalSavings = tokens
            .Join(
                wallet.Payments,
                token => token.EntityId,
                payment => payment.EntityId,
                (token, payment) => token.Savings(payment.Price))
            .Sum();

        return new WalletDto(
            wallet.Balance(),
            transactions,
            payments,
            saleIncomes,
            wallet.Payments.Sum(payment => payment.Price),
            totalSavings,
            tokens.Count,
            tokens.Any(token => token.RegularPrice is null));
    }
}
