using FluentAssertions;
using Payment.Domain.GiftCards;
using Payment.Domain.GroupPurchases;
using Payment.Domain.Products;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.GroupPurchases;

public class ShareIssuerTests
{
    private static readonly DateTime IssuedAt = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly ShareIssuer _shareIssuer = new();

    // A quarter of 199 EC is 49.75 EC, so 49 EC is not enough.
    [Theory]
    [InlineData(200, 49)]
    [InlineData(199, 49)]
    [InlineData(200, 151)]
    public void Share_below_a_quarter_of_the_regular_price_or_above_the_wallet_and_gift_card_together_is_rejected(
        int price, int amount)
    {
        var giftCard = CreateGiftCard(50);

        var issue = () => _shareIssuer.Issue(amount, CreateProduct(price), CreateWallet(100), giftCard, IssuedAt);

        issue.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(50)]
    [InlineData(150)]
    public void Share_from_exactly_a_quarter_of_the_regular_price_up_to_the_wallet_and_gift_card_together_is_accepted(
        int amount)
    {
        var giftCard = CreateGiftCard(50);

        var share = _shareIssuer.Issue(amount, CreateProduct(200), CreateWallet(100), giftCard, IssuedAt);

        share.Should().Be(new Share(amount, giftCard.Id));
    }

    private static Product CreateProduct(int price)
    {
        return new Product(
            Guid.NewGuid(), "Dunavski kej", WellKnownUsers.SecondExplorer, price, new DateOnly(2026, 10, 1));
    }

    private static Wallet CreateWallet(int balance)
    {
        var wallet = new Wallet(WellKnownUsers.Explorer);
        wallet.Deposit(WellKnownUsers.Administrator, balance, IssuedAt.AddHours(-1));
        return wallet;
    }

    private static GiftCard CreateGiftCard(int amount)
    {
        return new GiftCard(
            WellKnownUsers.SecondExplorer, WellKnownUsers.Explorer, amount, "Srećan put!", IssuedAt.AddDays(-1));
    }
}
