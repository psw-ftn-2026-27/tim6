using System.Net;
using FluentAssertions;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Purchase;

public class PurchaseCommandTests : BaseIntegrationTest
{
    public PurchaseCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Buyer_purchasing_their_cart_gets_a_payment_and_a_purchase_token_for_each_item_and_an_empty_cart()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");
        var product = ProductSeed.PaidTourInOffer;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var paymentCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.Id == WalletSeed.ReturningBuyersWalletWithPayments.Id).Payments.Count;

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var wallet = assertContext.Wallets.Single(wallet => wallet.Id == WalletSeed.ReturningBuyersWalletWithPayments.Id);
        wallet.Payments.Should().HaveCount(paymentCountBefore + 1);
        var payment = wallet.Payments.Single(payment => payment.EntityId == product.EntityId);
        payment.OwnerId.Should().Be(product.OwnerId);
        payment.Price.Should().Be(product.Price);
        payment.PaidAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore + 1);
        var token = assertContext.PurchaseTokens.Single(token => token.UserId == WalletSeed.ReturningBuyer && token.EntityId == product.EntityId);
        token.Name.Should().Be(product.Name);
        token.PriceAfterCoupon.Should().Be(CartSeed.ReturningBuyersCartWithPaidTour.Items.Single().Price);
        token.PurchasedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        assertContext.Carts.Single(cart => cart.Id == CartSeed.ReturningBuyersCartWithPaidTour.Id).Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Purchase_of_a_cart_with_tours_of_two_authors_gives_each_author_one_sale_income_and_opens_a_wallet_for_the_author_without_one()
    {
        var client = Factory.CreateClientFor(WalletSeed.MultiAuthorBuyer, "explorer");
        var authorsTour = ProductSeed.PaidTourInOffer;
        var walletlessAuthorsTour = ProductSeed.WalletlessAuthorsTourInOffer;
        var walletlessAuthorsSecondTour = ProductSeed.WalletlessAuthorsSecondTourInOffer;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var authorsSaleIncomeCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.UserId == authorsTour.OwnerId).SaleIncomes.Count;

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var authorsSaleIncomes = assertContext.Wallets.Single(wallet => wallet.UserId == authorsTour.OwnerId).SaleIncomes;
        authorsSaleIncomes.Should().HaveCount(authorsSaleIncomeCountBefore + 1);
        authorsSaleIncomes.Should().ContainSingle(saleIncome =>
            saleIncome.Amount == authorsTour.Price && saleIncome.ProductNames.SequenceEqual(new[] { authorsTour.Name }));
        var walletlessAuthorsIncome = assertContext.Wallets
            .Single(wallet => wallet.UserId == ProductSeed.WalletlessAuthor).SaleIncomes.Should().ContainSingle().Which;
        walletlessAuthorsIncome.Amount.Should().Be(walletlessAuthorsTour.Price + walletlessAuthorsSecondTour.Price);
        walletlessAuthorsIncome.ProductNames.Should().BeEquivalentTo([walletlessAuthorsTour.Name, walletlessAuthorsSecondTour.Name]);
        walletlessAuthorsIncome.ReceivedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Purchase_without_enough_EC_is_rejected_and_no_payment_token_sale_income_or_author_wallet_is_stored_and_the_cart_stays_the_same()
    {
        var client = Factory.CreateClientFor(WalletSeed.UnderfundedBuyer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var walletCountBefore = arrangeContext.Wallets.Count();
        var authorsSaleIncomeCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.UserId == ProductSeed.PaidTourInOffer.OwnerId).SaleIncomes.Count;
        var paymentCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.Id == WalletSeed.UnderfundedBuyersWallet.Id).Payments.Count;
        var itemCountBefore = arrangeContext.Carts
            .Single(cart => cart.Id == CartSeed.UnderfundedBuyersCartWithToursOfTwoAuthors.Id).Items.Count;

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.Single(wallet => wallet.Id == WalletSeed.UnderfundedBuyersWallet.Id)
            .Payments.Count.Should().Be(paymentCountBefore);
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Carts.Single(cart => cart.Id == CartSeed.UnderfundedBuyersCartWithToursOfTwoAuthors.Id)
            .Items.Count.Should().Be(itemCountBefore);
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
        assertContext.Wallets.Single(wallet => wallet.UserId == ProductSeed.PaidTourInOffer.OwnerId)
            .SaleIncomes.Count.Should().Be(authorsSaleIncomeCountBefore);
    }

    [Fact]
    public async Task Purchase_by_a_buyer_without_a_cart_is_rejected_as_a_cart_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var walletCountBefore = arrangeContext.Wallets.Count();

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
    }

    [Fact]
    public async Task Buyer_without_a_wallet_cannot_purchase_their_cart()
    {
        var client = Factory.CreateClientFor(WalletSeed.WalletlessBuyer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var walletCountBefore = arrangeContext.Wallets.Count();
        var itemCountBefore = arrangeContext.Carts
            .Single(cart => cart.Id == CartSeed.WalletlessBuyersCartWithFreeTour.Id).Items.Count;

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.PurchaseTokens.Count().Should().Be(tokenCountBefore);
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
        assertContext.Carts.Single(cart => cart.Id == CartSeed.WalletlessBuyersCartWithFreeTour.Id)
            .Items.Count.Should().Be(itemCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_purchase_a_cart()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_purchase_a_cart()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync("/api/payment/purchases/mine", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Purchase_with_benefits_charges_only_the_uncovered_amount_and_redeems_and_records_the_benefits()
    {
        var client = Factory.CreateClientFor(WalletSeed.ReturningBuyer, "explorer");
        var coupon = CouponSeed.ExplorersAllProductsCoupon;
        var giftCard = GiftCardSeed.ValidCardReceivedByReturningBuyer;
        var product = ProductSeed.PaidTourInOffer;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var paymentCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.Id == WalletSeed.ReturningBuyersWalletWithPayments.Id).Payments.Count;

        var response = await client.PostAsync(
            $"/api/payment/purchases/mine?couponCode={coupon.Code}&giftCardId={giftCard.Id}",
            null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var wallet = assertContext.Wallets.Single(wallet => wallet.Id == WalletSeed.ReturningBuyersWalletWithPayments.Id);
        wallet.Payments.Should().HaveCount(paymentCountBefore + 1);
        wallet.Payments.Single(payment => payment.EntityId == product.EntityId).Price.Should().Be(20);
        assertContext.Carts.Single(cart => cart.Id == CartSeed.ReturningBuyersCartWithPaidTour.Id).Items.Should().BeEmpty();
        var token = assertContext.PurchaseTokens.Single(token =>
            token.UserId == WalletSeed.ReturningBuyer && token.EntityId == product.EntityId);
        token.CouponId.Should().Be(coupon.Id);
        token.CouponDiscount.Should().Be(30);
        token.OwnerId.Should().Be(product.OwnerId);
        token.PriceAfterCoupon.Should().Be(270);
        assertContext.Coupons.Single(stored => stored.Id == coupon.Id).RedeemedByUserIds
            .Should().Contain(WalletSeed.ReturningBuyer);
        var storedGiftCard = assertContext.GiftCards.Single(stored => stored.Id == giftCard.Id);
        storedGiftCard.IsRedeemed.Should().BeTrue();
        storedGiftCard.RedeemedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Rejected_purchase_keeps_wallet_cart_tokens_coupon_and_gift_card_unchanged()
    {
        var client = Factory.CreateClientFor(WalletSeed.UnderfundedBuyer, "explorer");
        var coupon = CouponSeed.ExplorersAllProductsCoupon;
        var foreignGiftCard = GiftCardSeed.ValidCardReceivedByReturningBuyer;
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var tokenCountBefore = arrangeContext.PurchaseTokens.Count();
        var paymentCountBefore = arrangeContext.Wallets
            .Single(wallet => wallet.Id == WalletSeed.UnderfundedBuyersWallet.Id).Payments.Count;
        var itemCountBefore = arrangeContext.Carts
            .Single(cart => cart.Id == CartSeed.UnderfundedBuyersCartWithToursOfTwoAuthors.Id).Items.Count;

        var response = await client.PostAsync(
            $"/api/payment/purchases/mine?couponCode={coupon.Code}&giftCardId={foreignGiftCard.Id}",
            null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.Single(wallet => wallet.Id == WalletSeed.UnderfundedBuyersWallet.Id)
            .Payments.Should().HaveCount(paymentCountBefore);
        assertContext.Carts.Single(cart => cart.Id == CartSeed.UnderfundedBuyersCartWithToursOfTwoAuthors.Id)
            .Items.Should().HaveCount(itemCountBefore);
        assertContext.PurchaseTokens.Should().HaveCount(tokenCountBefore);
        assertContext.Coupons.Single(stored => stored.Id == coupon.Id).RedeemedByUserIds.Should().BeEmpty();
        assertContext.GiftCards.Single(stored => stored.Id == foreignGiftCard.Id).IsRedeemed.Should().BeFalse();
    }
}
