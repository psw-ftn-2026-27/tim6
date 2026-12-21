using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.MyWallet;
using Payment.Domain.Wallets;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.MyWallet;

public class MyWalletCommandTests : BaseIntegrationTest
{
    public MyWalletCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_opening_their_wallet_for_the_first_time_gets_a_wallet_of_their_own()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var walletCountBefore = arrangeContext.Wallets.Count();

        var response = await client.PostAsync("/api/payment/wallets/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.Count().Should().Be(walletCountBefore + 1);
        assertContext.Wallets.Should().ContainSingle(wallet => wallet.UserId == WellKnownUsers.SecondExplorer);
    }

    [Fact]
    public async Task Explorer_opening_their_wallet_again_does_not_get_a_second_wallet()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var walletCountBefore = arrangeContext.Wallets.Count();

        var response = await client.PostAsync("/api/payment/wallets/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
        var stored = assertContext.Wallets.Single(wallet => wallet.UserId == WellKnownUsers.Explorer);
        stored.Id.Should().Be(WalletSeed.ExplorersNewWallet.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_a_wallet()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync("/api/payment/wallets/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_a_wallet()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync("/api/payment/wallets/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Explorer_tops_up_their_wallet_and_a_top_up_with_the_amount_and_time_is_stored_in_their_wallet()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var transactionCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.Id == WalletSeed.ExplorersNewWallet.Id).Transactions.Count;

        var response = await client.PostAsJsonAsync("/api/payment/wallets/mine/top-ups", new TopUpDto(250));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Wallets.Single(wallet => wallet.Id == WalletSeed.ExplorersNewWallet.Id);
        stored.Transactions.Should().HaveCount(transactionCountBefore + 1);
        var topUp = stored.Transactions.Single();
        topUp.Type.Should().Be(TransactionType.TopUp);
        topUp.AdministratorId.Should().BeNull();
        topUp.Amount.Should().Be(250);
        topUp.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Top_up_of_zero_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var transactionCountBefore = arrangeContext.Wallets.SelectMany(wallet => wallet.Transactions).Count();

        var response = await client.PostAsJsonAsync("/api/payment/wallets/mine/top-ups", new TopUpDto(0));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.SelectMany(wallet => wallet.Transactions).Count().Should().Be(transactionCountBefore);
    }

    [Fact]
    public async Task Top_up_into_a_wallet_that_does_not_exist_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var transactionCountBefore = arrangeContext.Wallets.SelectMany(wallet => wallet.Transactions).Count();

        var response = await client.PostAsJsonAsync("/api/payment/wallets/mine/top-ups", new TopUpDto(250));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.SelectMany(wallet => wallet.Transactions).Count().Should().Be(transactionCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_top_up_a_wallet()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/payment/wallets/mine/top-ups", new TopUpDto(250));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_top_up_a_wallet()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/payment/wallets/mine/top-ups", new TopUpDto(250));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
