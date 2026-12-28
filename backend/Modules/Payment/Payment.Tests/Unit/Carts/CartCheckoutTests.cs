using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Coupons;
using Payment.Domain.GiftCards;
using Payment.Domain.Products;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Carts;

public class CartCheckoutTests
{
    private static readonly DateTime PurchasedAt = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly OfferedOn = new(2026, 10, 1);

    private readonly CartCheckout _cartCheckout = new();

    [Fact]
    public void Coupon_is_applied_before_the_gift_card_and_the_unused_gift_card_amount_is_reported()
    {
        var product = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(product.EntityId, product.Name, product.Price);
        var coupon = new Coupon(product.OwnerId, product.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));
        var giftCard = new GiftCard(WellKnownUsers.SecondExplorer, cart.UserId, 500, "Srećan put!", PurchasedAt.AddDays(-1));

        var cartPrice = _cartCheckout.CalculatePrice(cart, [product], coupon, giftCard, PurchasedAt);

        var item = cartPrice.Items.Should().ContainSingle().Which;
        item.CouponDiscount.Should().Be(30);
        cartPrice.TotalAfterCoupon.Should().Be(270);
        cartPrice.GiftCardCoverage.Should().Be(270);
        cartPrice.WalletCharge.Should().Be(0);
        cartPrice.GiftCardWaste.Should().Be(230);
    }

    [Fact]
    public void Coupon_for_all_of_an_owners_products_discounts_their_most_expensive_cart_item()
    {
        var ownerId = WellKnownUsers.SecondExplorer;
        var cheaperProduct = new Product(Guid.NewGuid(), "Bački salaši", ownerId, 150, OfferedOn);
        var expensiveProduct = new Product(Guid.NewGuid(), "Vinogradi", ownerId, 300, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(cheaperProduct.EntityId, cheaperProduct.Name, cheaperProduct.Price);
        cart.AddItem(expensiveProduct.EntityId, expensiveProduct.Name, expensiveProduct.Price);
        var coupon = new Coupon(ownerId, null, 20, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

        var cartPrice = _cartCheckout.CalculatePrice(cart, [cheaperProduct, expensiveProduct], coupon, null, PurchasedAt);

        cartPrice.Items.Single(item => item.EntityId == cheaperProduct.EntityId).CouponDiscount.Should().Be(0);
        cartPrice.Items.Single(item => item.EntityId == expensiveProduct.EntityId).CouponDiscount.Should().Be(60);
    }

    [Fact]
    public void Coupon_for_all_products_uses_cart_prices_when_product_price_has_changed()
    {
        var ownerId = WellKnownUsers.SecondExplorer;
        var changedProduct = new Product(Guid.NewGuid(), "Bački salaši", ownerId, 150, OfferedOn);
        var mostExpensiveCartProduct = new Product(Guid.NewGuid(), "Vinogradi", ownerId, 300, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(changedProduct.EntityId, changedProduct.Name, changedProduct.Price);
        cart.AddItem(mostExpensiveCartProduct.EntityId, mostExpensiveCartProduct.Name, mostExpensiveCartProduct.Price);
        changedProduct.PutInOfferAgain(changedProduct.Name, 400);
        var coupon = new Coupon(ownerId, null, 20, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

        var cartPrice = _cartCheckout.CalculatePrice(
            cart,
            [changedProduct, mostExpensiveCartProduct],
            coupon,
            null,
            PurchasedAt);

        cartPrice.Items.Single(item => item.EntityId == changedProduct.EntityId).CouponDiscount.Should().Be(0);
        cartPrice.Items.Single(item => item.EntityId == mostExpensiveCartProduct.EntityId).CouponDiscount.Should().Be(60);
    }

    [Fact]
    public void Fractional_coupon_discount_is_rounded_up_to_the_next_whole_ec()
    {
        var product = new Product(Guid.NewGuid(), "Vinogradi", WellKnownUsers.SecondExplorer, 99, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(product.EntityId, product.Name, product.Price);
        var coupon = new Coupon(product.OwnerId, product.Id, 15, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

        var cartPrice = _cartCheckout.CalculatePrice(cart, [product], coupon, null, PurchasedAt);

        cartPrice.Items.Should().ContainSingle().Which.CouponDiscount.Should().Be(15);
    }

    [Fact]
    public void Product_coupon_without_its_product_in_the_cart_cannot_be_applied()
    {
        var cartProduct = new Product(Guid.NewGuid(), "Bački salaši", WellKnownUsers.SecondExplorer, 150, OfferedOn);
        var otherProduct = new Product(Guid.NewGuid(), "Vinogradi", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(cartProduct.EntityId, cartProduct.Name, cartProduct.Price);
        var coupon = new Coupon(otherProduct.OwnerId, otherProduct.Id, 20, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

        var calculatePrice = () => _cartCheckout.CalculatePrice(cart, [cartProduct, otherProduct], coupon, null, PurchasedAt);

        calculatePrice.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cart_with_a_product_that_is_not_in_the_offer_cannot_be_purchased_and_the_wallet_stays_without_payments()
    {
        var productInOffer = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var withdrawnProduct = new Product(Guid.NewGuid(), "Bački salaši", WellKnownUsers.SecondExplorer, 150, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(productInOffer.EntityId, productInOffer.Name, productInOffer.Price);
        cart.AddItem(withdrawnProduct.EntityId, withdrawnProduct.Name, withdrawnProduct.Price);
        withdrawnProduct.WithdrawFromOffer();
        var wallet = new Wallet(WellKnownUsers.Explorer);
        wallet.Deposit(WellKnownUsers.Administrator, 1000, PurchasedAt.AddHours(-1));

        var purchase = () => _cartCheckout.Purchase(
            cart,
            wallet,
            [],
            [productInOffer, withdrawnProduct],
            null,
            null,
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        wallet.Payments.Should().BeEmpty();
    }

    [Fact]
    public void Each_author_in_a_purchased_cart_gets_one_sale_income_of_their_items_prices_after_the_coupon_regardless_of_the_gift_card()
    {
        var firstAuthor = WellKnownUsers.SecondExplorer;
        var secondAuthor = Guid.NewGuid();
        var discountedProduct = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", firstAuthor, 300, OfferedOn);
        var otherProductOfFirstAuthor = new Product(Guid.NewGuid(), "Bački salaši", firstAuthor, 100, OfferedOn);
        var productOfSecondAuthor = new Product(Guid.NewGuid(), "Šetnja tvrđavom", secondAuthor, 200, OfferedOn);
        var cart = CreateCartWith(discountedProduct, otherProductOfFirstAuthor, productOfSecondAuthor);
        var buyersWallet = CreateBuyersWalletWith(1000);
        var firstAuthorsWallet = new Wallet(firstAuthor);
        var secondAuthorsWallet = new Wallet(secondAuthor);
        var coupon = new Coupon(firstAuthor, discountedProduct.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));
        var giftCard = new GiftCard(WellKnownUsers.Administrator, cart.UserId, 250, "Srećan put!", PurchasedAt.AddDays(-1));

        _cartCheckout.Purchase(
            cart,
            buyersWallet,
            [firstAuthorsWallet, secondAuthorsWallet],
            [discountedProduct, otherProductOfFirstAuthor, productOfSecondAuthor],
            coupon,
            giftCard,
            PurchasedAt);

        var firstIncome = firstAuthorsWallet.SaleIncomes.Should().ContainSingle().Which;
        firstIncome.Amount.Should().Be(370);
        firstIncome.ProductNames.Should().BeEquivalentTo([discountedProduct.Name, otherProductOfFirstAuthor.Name]);
        firstIncome.ReceivedAt.Should().Be(PurchasedAt);
        var secondIncome = secondAuthorsWallet.SaleIncomes.Should().ContainSingle().Which;
        secondIncome.Amount.Should().Be(200);
        secondIncome.ProductNames.Should().BeEquivalentTo([productOfSecondAuthor.Name]);
    }

    [Fact]
    public void Author_whose_items_in_the_purchase_are_all_free_gets_no_sale_income()
    {
        var freeAuthor = WellKnownUsers.SecondExplorer;
        var paidAuthor = Guid.NewGuid();
        var freeProduct = new Product(Guid.NewGuid(), "Šetnja tvrđavom", freeAuthor, 0, OfferedOn);
        var paidProduct = new Product(Guid.NewGuid(), "Bački salaši", paidAuthor, 150, OfferedOn);
        var cart = CreateCartWith(freeProduct, paidProduct);
        var freeAuthorsWallet = new Wallet(freeAuthor);
        var paidAuthorsWallet = new Wallet(paidAuthor);

        _cartCheckout.Purchase(
            cart,
            CreateBuyersWalletWith(1000),
            [freeAuthorsWallet, paidAuthorsWallet],
            [freeProduct, paidProduct],
            null,
            null,
            PurchasedAt);

        freeAuthorsWallet.SaleIncomes.Should().BeEmpty();
    }

    [Fact]
    public void Purchased_cart_gives_each_item_a_token_with_its_products_owner_and_its_price_after_the_coupon_regardless_of_the_gift_card()
    {
        var firstAuthor = WellKnownUsers.SecondExplorer;
        var secondAuthor = Guid.NewGuid();
        var discountedProduct = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", firstAuthor, 300);
        var productOfSecondAuthor = new Product(Guid.NewGuid(), "Šetnja tvrđavom", secondAuthor, 100);
        var cart = CreateCartWith(discountedProduct, productOfSecondAuthor);
        var coupon = new Coupon(firstAuthor, discountedProduct.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));
        var giftCard = new GiftCard(WellKnownUsers.Administrator, cart.UserId, 250, "Srećan put!", PurchasedAt.AddDays(-1));

        var tokens = _cartCheckout.Purchase(
            cart,
            CreateBuyersWalletWith(1000),
            [new Wallet(firstAuthor), new Wallet(secondAuthor)],
            [discountedProduct, productOfSecondAuthor],
            coupon,
            giftCard,
            PurchasedAt);

        var discountedToken = tokens.Single(token => token.EntityId == discountedProduct.EntityId);
        discountedToken.OwnerId.Should().Be(firstAuthor);
        discountedToken.PriceAfterCoupon.Should().Be(270);
        var otherToken = tokens.Single(token => token.EntityId == productOfSecondAuthor.EntityId);
        otherToken.OwnerId.Should().Be(secondAuthor);
        otherToken.PriceAfterCoupon.Should().Be(100);
    }

    [Fact]
    public void Purchase_of_an_item_whose_price_changed_after_adding_charges_its_current_price_less_the_coupon_and_records_it_as_paid()
    {
        var product = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var cart = CreateCartWith(product);
        cart.ChangeItemPrice(product.EntityId, 200);
        var coupon = new Coupon(product.OwnerId, product.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));
        var buyersWallet = CreateBuyersWalletWith(1000);

        var tokens = _cartCheckout.Purchase(
            cart,
            buyersWallet,
            [new Wallet(product.OwnerId)],
            [product],
            coupon,
            null,
            PurchasedAt);

        buyersWallet.Payments.Should().ContainSingle().Which.Price.Should().Be(180);
        tokens.Should().ContainSingle().Which.PriceAfterCoupon.Should().Be(180);
    }

    [Fact]
    public void Purchase_of_a_product_on_sale_records_its_regular_price_instead_of_the_reduced_one()
    {
        var product = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(product.EntityId, product.Name, 240);

        var tokens = _cartCheckout.Purchase(
            cart,
            CreateBuyersWalletWith(1000),
            [new Wallet(product.OwnerId)],
            [product],
            null,
            null,
            PurchasedAt);

        tokens.Should().ContainSingle().Which.RegularPrice.Should().Be(300);
    }

    private static Cart CreateCartWith(params Product[] products)
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        foreach (var product in products)
            cart.AddItem(product.EntityId, product.Name, product.Price);
        return cart;
    }

    private static Wallet CreateBuyersWalletWith(int amount)
    {
        var wallet = new Wallet(WellKnownUsers.Explorer);
        wallet.Deposit(WellKnownUsers.Administrator, amount, PurchasedAt.AddHours(-1));
        return wallet;
    }
}
