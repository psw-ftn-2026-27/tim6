using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.MyWallet;
using Payment.Application.Wallets;
using Payment.Domain.Wallets;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.MyWallet;

public class MyWalletQueryTests : BaseIntegrationTest
{
    public MyWalletQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_with_a_newly_opened_wallet_sees_a_zero_balance_no_transactions_and_zero_spending_totals()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var wallet = await client.GetFromJsonAsync<WalletDto>("/api/payment/wallets/mine", JsonOptions);

        wallet!.Balance.Should().Be(0);
        wallet.Transactions.Should().BeEmpty();
        wallet.TotalSpent.Should().Be(0);
        wallet.TotalSavings.Should().Be(0);
        wallet.PurchasedTourCount.Should().Be(0);
        wallet.HasPurchasesWithoutRegularPrice.Should().BeFalse();
    }

    [Fact]
    public async Task Buyer_sees_their_spending_without_sent_gift_cards_their_savings_and_all_their_tours_without_others_purchases()
    {
        var client = Factory.CreateClientFor(WalletSeed.SavingBuyer, "explorer");
        var expectedSpent = WalletSeed.SavingBuyersWalletWithPaymentsAndSentGiftCard.Payments.Sum(payment => payment.Price);
        var expectedTourCount = PurchaseTokenSeed.All.Count(token => token.UserId == WalletSeed.SavingBuyer);

        var wallet = await client.GetFromJsonAsync<WalletDto>("/api/payment/wallets/mine", JsonOptions);

        wallet!.TotalSpent.Should().Be(expectedSpent);
        wallet.TotalSavings.Should().Be(140);
        wallet.PurchasedTourCount.Should().Be(expectedTourCount);
        wallet.HasPurchasesWithoutRegularPrice.Should().BeTrue();
    }

    [Fact]
    public async Task Explorer_who_never_opened_a_wallet_is_told_it_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync("/api/payment/wallets/mine");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Buyer_sees_their_payments_with_name_price_and_time_beside_their_deposits_and_without_others_payments()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");
        var seeded = WalletSeed.ReturningBuyersWalletWithPayments;
        var expectedPayments = seeded.Payments
            .Select(payment => new PaymentDto(payment.Id, payment.EntityId, payment.Name, payment.Price, payment.PaidAt));

        var wallet = await client.GetFromJsonAsync<WalletDto>("/api/payment/wallets/mine", JsonOptions);

        wallet!.Payments.Should().BeEquivalentTo(expectedPayments);
        wallet.Transactions.Select(transaction => transaction.Id)
            .Should().BeEquivalentTo(seeded.Transactions.Select(transaction => transaction.Id));
    }

    [Fact]
    public async Task Author_sees_their_sale_incomes_with_amount_time_and_product_names()
    {
        var client = Factory.CreateClientFor(WalletSeed.SellingAuthor, "explorer");
        var expectedSaleIncomes = WalletSeed.SellingAuthorsWalletWithSaleIncome.SaleIncomes
            .Select(saleIncome => new SaleIncomeDto(saleIncome.Id, saleIncome.Amount, saleIncome.ReceivedAt, saleIncome.ProductNames));

        var wallet = await client.GetFromJsonAsync<WalletDto>("/api/payment/wallets/mine", JsonOptions);

        wallet!.SaleIncomes.Should().BeEquivalentTo(expectedSaleIncomes);
        wallet.Balance.Should().Be(WalletSeed.SellingAuthorsWalletWithSaleIncome.Balance());
    }

    [Fact]
    public async Task Explorer_sees_the_type_of_each_transaction_a_top_up_as_a_top_up_and_a_deposit_as_an_administrator_deposit()
    {
        var client = Factory.CreateClientFor(WalletSeed.ToppingUpExplorer, "explorer");

        var wallet = await client.GetFromJsonAsync<WalletDto>("/api/payment/wallets/mine", JsonOptions);

        wallet!.Transactions.Should().ContainSingle(transaction =>
            transaction.Id == WalletSeed.TopUp.Id && transaction.Type == TransactionType.TopUp);
        wallet.Transactions.Should().ContainSingle(transaction =>
            transaction.Id == WalletSeed.DepositBeforeTopUp.Id && transaction.Type == TransactionType.AdministratorDeposit);
    }
}
