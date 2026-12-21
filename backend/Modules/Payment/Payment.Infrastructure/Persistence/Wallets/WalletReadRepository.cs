using Microsoft.EntityFrameworkCore;
using Payment.Application.MyWallet;
using Payment.Application.WalletManagement;
using Payment.Application.Wallets;
using Shared.Domain;

namespace Payment.Infrastructure.Persistence.Wallets;

internal sealed class WalletReadRepository : IWalletReadRepository
{
    private readonly PaymentDbContext _dbContext;

    public WalletReadRepository(PaymentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<TransactionDto>> GetTransactionsAsync(Guid walletId)
    {
        return _dbContext.Wallets
            .Where(wallet => wallet.Id == walletId)
            .SelectMany(wallet => wallet.Transactions)
            .OrderByDescending(transaction => transaction.CreatedAt)
            .Select(transaction => new TransactionDto(
                transaction.Id,
                transaction.Type,
                transaction.Amount,
                transaction.CreatedAt,
                transaction.IsCancelled,
                transaction.CancelledAt,
                transaction.CancellationReason))
            .ToListAsync();
    }

    public Task<List<PaymentDto>> GetPaymentsAsync(Guid walletId)
    {
        return _dbContext.Wallets
            .Where(wallet => wallet.Id == walletId)
            .SelectMany(wallet => wallet.Payments)
            .OrderByDescending(payment => payment.PaidAt)
            .Select(payment => new PaymentDto(
                payment.Id,
                payment.EntityId,
                payment.Name,
                payment.Price,
                payment.PaidAt))
            .ToListAsync();
    }

    public Task<List<SaleIncomeDto>> GetSaleIncomesAsync(Guid walletId)
    {
        return _dbContext.Wallets
            .Where(wallet => wallet.Id == walletId)
            .SelectMany(wallet => wallet.SaleIncomes)
            .OrderByDescending(saleIncome => saleIncome.ReceivedAt)
            .Select(saleIncome => new SaleIncomeDto(
                saleIncome.Id,
                saleIncome.Amount,
                saleIncome.ReceivedAt,
                saleIncome.ProductNames))
            .ToListAsync();
    }

    public async Task<PageResult<WalletBalanceDto>> GetPageAsync(int page, int pageSize)
    {
        var orderedWallets = _dbContext.Wallets.OrderBy(wallet => wallet.Id);

        var totalCount = await orderedWallets.CountAsync();
        var items = await orderedWallets
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(wallet => new WalletBalanceDto(
                wallet.Id,
                wallet.UserId,
                wallet.Transactions
                    .Where(transaction => !transaction.IsCancelled)
                    .Sum(transaction => transaction.Amount)
                    - wallet.Payments.Sum(payment => payment.Price)
                    + wallet.SaleIncomes.Sum(saleIncome => saleIncome.Amount)))
            .ToListAsync();

        return new PageResult<WalletBalanceDto>(items, totalCount);
    }
}
