using Payment.Application.Wallets;

namespace Payment.Application.MyWallet;

public sealed record WalletDto(
    int Balance,
    List<TransactionDto> Transactions,
    List<PaymentDto> Payments,
    List<SaleIncomeDto> SaleIncomes,
    int TotalSpent,
    int TotalSavings,
    int PurchasedTourCount,
    bool HasPurchasesWithoutRegularPrice);
