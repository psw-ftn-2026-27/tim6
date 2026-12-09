using Payment.Domain.Carts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Payment.Domain.Wallets;

public sealed class Wallet : AggregateRoot
{
    public Guid UserId { get; private set; }
    private readonly List<Transaction> _transactions = [];
    public IReadOnlyList<Transaction> Transactions => _transactions;
    private readonly List<Payment> _payments = [];
    public IReadOnlyList<Payment> Payments => _payments;
    private readonly List<SaleIncome> _saleIncomes = [];
    public IReadOnlyList<SaleIncome> SaleIncomes => _saleIncomes;

    private Wallet() { }

    public Wallet(Guid userId) : base(Guid.NewGuid())
    {
        UserId = userId;
    }

    public int Balance()
    {
        return _transactions
            .Where(transaction => !transaction.IsCancelled)
            .Sum(transaction => transaction.Amount)
            - _payments.Sum(payment => payment.Price)
            + _saleIncomes.Sum(saleIncome => saleIncome.Amount);
    }

    public void Deposit(Guid administratorId, int amount, DateTime createdAt)
    {
        _transactions.Add(new Transaction(TransactionType.AdministratorDeposit, administratorId, amount, createdAt));
    }

    public void TopUp(int amount, DateTime createdAt)
    {
        _transactions.Add(new Transaction(TransactionType.TopUp, null, amount, createdAt));
    }

    public void ReceiveSaleIncome(int amount, List<string> productNames, DateTime receivedAt)
    {
        _saleIncomes.Add(new SaleIncome(amount, productNames, receivedAt));
    }

    public void Spend(int amount, DateTime createdAt)
    {
        if (amount > Balance())
        {
            throw new DomainException("The wallet does not have enough EC.");
        }

        _transactions.Add(new Transaction(amount, createdAt));
    }

    public void CancelTransaction(Guid transactionId, string reason, DateTime cancelledAt)
    {
        var transaction = _transactions.FirstOrDefault(transaction => transaction.Id == transactionId);
        if (transaction is null)
        {
            throw new NotFoundException($"Transaction {transactionId} does not exist in wallet {Id}.");
        }

        if (!transaction.IsCancelled && Balance() - transaction.Amount < 0)
        {
            throw new DomainException("A deposit cannot be cancelled when it would leave the wallet with a negative balance.");
        }

        transaction.Cancel(reason, cancelledAt);
    }

    public void Pay(IReadOnlyList<CartItem> items, IReadOnlyDictionary<Guid, Guid> ownerIds, DateTime paidAt)
    {
        Pay(
            items.Select(item => new CartItemPrice(
                item.EntityId,
                item.Name,
                item.Price,
                0,
                item.Price,
                item.Price,
                null)).ToList(),
            ownerIds,
            paidAt);
    }

    public void Pay(IReadOnlyList<CartItemPrice> itemPrices, IReadOnlyDictionary<Guid, Guid> ownerIds, DateTime paidAt)
    {
        if (Balance() < itemPrices.Sum(item => item.WalletCharge))
        {
            throw new DomainException("The wallet balance is not enough to pay for the items.");
        }

        foreach (var item in itemPrices)
        {
            _payments.Add(new Payment(item.EntityId, item.Name, ownerIds[item.EntityId], item.WalletCharge, paidAt));
        }
    }
}
