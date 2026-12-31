using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Purchase;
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

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", SeenPricesOf(CartSeed.ReturningBuyersCartWithPaidTour));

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

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", SeenPricesOf(CartSeed.MultiAuthorBuyersCartWithToursOfTwoAuthors));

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

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", SeenPricesOf(CartSeed.UnderfundedBuyersCartWithToursOfTwoAuthors));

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

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", new PurchaseCartDto([]));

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

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", SeenPricesOf(CartSeed.WalletlessBuyersCartWithFreeTour));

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

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", new PurchaseCartDto([]));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_purchase_a_cart()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", new PurchaseCartDto([]));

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

        var response = await client.PostAsJsonAsync(
            $"/api/payment/purchases/mine?couponCode={coupon.Code}&giftCardId={giftCard.Id}",
            SeenPricesOf(CartSeed.ReturningBuyersCartWithPaidTour));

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

        var response = await client.PostAsJsonAsync(
            $"/api/payment/purchases/mine?couponCode={coupon.Code}&giftCardId={foreignGiftCard.Id}",
            SeenPricesOf(CartSeed.UnderfundedBuyersCartWithToursOfTwoAuthors));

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

    [Fact]
    public async Task Buyer_purchasing_tours_on_a_tiered_discount_pays_the_valid_tiers_and_takes_a_seat_for_each_tour()
    {
        var client = Factory.CreateClientFor(WalletSeed.TieredDiscountBuyer, "explorer");
        var firstTierTour = ProductSeed.TourWithFreeSeatsInFirstTier;
        var secondTierTour = ProductSeed.TourWithFullFirstTier;
        var purchase = new PurchaseCartDto(new() { [firstTierTour.EntityId] = 140, [secondTierTour.EntityId] = 80 });

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", purchase);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var payments = assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.TieredDiscountBuyer).Payments;
        payments.Should().HaveCount(2);
        payments.Single(payment => payment.EntityId == firstTierTour.EntityId).Price.Should().Be(140);
        payments.Single(payment => payment.EntityId == secondTierTour.EntityId).Price.Should().Be(80);
        assertContext.PurchaseTokens
            .Where(token => token.UserId == WalletSeed.TieredDiscountBuyer)
            .Select(token => token.EntityId)
            .Should().BeEquivalentTo([firstTierTour.EntityId, secondTierTour.EntityId]);
        var discount = assertContext.Discounts.Single(discount => discount.Id == DiscountSeed.ActiveTieredDiscountOnThreeTours.Id);
        discount.TakenSeatCount(firstTierTour.Id).Should().Be(1);
        discount.TakenSeatCount(secondTierTour.Id).Should().Be(2);
        assertContext.Carts.Single(cart => cart.Id == CartSeed.TieredDiscountBuyersCartWithTwoTours.Id).Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Purchase_rejected_because_a_price_went_up_stores_nothing_and_the_cart_stays_the_same()
    {
        var client = Factory.CreateClientFor(WalletSeed.TieredDiscountBuyer, "explorer");
        var seenPrices = SeenPricesOf(CartSeed.TieredDiscountBuyersCartWithTwoTours);
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var walletCountBefore = arrangeContext.Wallets.Count();
        var takenSeatCountBefore = arrangeContext.Discounts
            .Single(discount => discount.Id == DiscountSeed.ActiveTieredDiscountOnThreeTours.Id).TakenSeats.Count;

        var response = await client.PostAsJsonAsync("/api/payment/purchases/mine", seenPrices);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Wallets.Single(wallet => wallet.UserId == WalletSeed.TieredDiscountBuyer).Payments.Should().BeEmpty();
        assertContext.Wallets.Count().Should().Be(walletCountBefore);
        assertContext.PurchaseTokens.Any(token => token.UserId == WalletSeed.TieredDiscountBuyer).Should().BeFalse();
        assertContext.Discounts.Single(discount => discount.Id == DiscountSeed.ActiveTieredDiscountOnThreeTours.Id)
            .TakenSeats.Should().HaveCount(takenSeatCountBefore);
        assertContext.Carts.Single(cart => cart.Id == CartSeed.TieredDiscountBuyersCartWithTwoTours.Id).Items.Should().HaveCount(2);
    }

    private static PurchaseCartDto SeenPricesOf(Payment.Domain.Carts.Cart cart)
    {
        return new PurchaseCartDto(cart.Items.ToDictionary(item => item.EntityId, item => item.Price));
    }
}
