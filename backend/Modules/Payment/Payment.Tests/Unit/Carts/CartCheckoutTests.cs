using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Coupons;
using Payment.Domain.Discounts;
using Payment.Domain.GiftCards;
using Payment.Domain.GroupPurchases;
using Payment.Domain.Products;
using Payment.Domain.PurchaseTokens;
using Payment.Domain.Wallets;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Carts;

public class CartCheckoutTests
{
    private static readonly DateTime PurchasedAt = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly OfferedOn = new(2026, 10, 1);

    private static readonly Guid GroupFriend = Guid.Parse("40000000-0000-0000-0000-00000000000e");

    private readonly CartCheckout _cartCheckout = new();

    [Fact]
    public void Coupon_is_applied_before_the_gift_card_and_the_unused_gift_card_amount_is_reported()
    {
        var product = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(product.EntityId, product.Name, product.Price);
        var coupon = new Coupon(product.OwnerId, product.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));
        var giftCard = new GiftCard(WellKnownUsers.SecondExplorer, cart.UserId, 500, "Srećan put!", PurchasedAt.AddDays(-1));

        var cartPrice = _cartCheckout.CalculatePrice(cart, [product], [], coupon, giftCard, PurchasedAt);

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

        var cartPrice = _cartCheckout.CalculatePrice(cart, [cheaperProduct, expensiveProduct], [], coupon, null, PurchasedAt);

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
            [],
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

        var cartPrice = _cartCheckout.CalculatePrice(cart, [product], [], coupon, null, PurchasedAt);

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

        var calculatePrice = () => _cartCheckout.CalculatePrice(cart, [cartProduct, otherProduct], [], coupon, null, PurchasedAt);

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
            [],
            SeenPricesOf(cart),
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
            [],
            SeenPricesOf(cart),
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
            [],
            SeenPricesOf(cart),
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
            [],
            SeenPricesOf(cart),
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
            [],
            SeenPricesOf(cart),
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
            [],
            SeenPricesOf(cart),
            null,
            null,
            PurchasedAt);

        tokens.Should().ContainSingle().Which.RegularPrice.Should().Be(300);
    }

    [Fact]
    public void Group_price_uses_the_active_discount()
    {
        var product = CreateGroupProduct();
        var discount = CreateDiscount(product, 15, PurchasedAt);

        var groupPrice = _cartCheckout.CalculateGroupPrice(product, [discount], 3, DateOnly.FromDateTime(PurchasedAt));

        groupPrice.PricePerPerson.Should().Be(255);
        groupPrice.Total.Should().Be(765);
    }

    [Fact]
    public void Group_price_without_an_active_discount_uses_the_regular_price()
    {
        var product = CreateGroupProduct();
        var scheduledDiscount = CreateDiscount(product, 15, PurchasedAt.AddDays(1));

        var groupPrice = _cartCheckout.CalculateGroupPrice(product, [scheduledDiscount], 3, DateOnly.FromDateTime(PurchasedAt));

        groupPrice.PricePerPerson.Should().Be(300);
        groupPrice.Total.Should().Be(900);
    }

    [Fact]
    public void Group_price_of_a_product_with_a_scale_follows_the_tier_the_group_reaches()
    {
        var product = CreateGroupProduct();
        product.SetGroupPriceScale(product.OwnerId, new GroupPriceScale([new(3, 20)]));

        var groupPrice = _cartCheckout.CalculateGroupPrice(product, [], 3, DateOnly.FromDateTime(PurchasedAt));

        groupPrice.PricePerPerson.Should().Be(240);
        groupPrice.Total.Should().Be(720);
    }

    [Fact]
    public void Completed_group_purchase_is_charged_by_the_discount_valid_at_completion_and_not_at_opening()
    {
        var product = CreateGroupProduct();
        var discountAtOpening = CreateDiscount(product, 50, PurchasedAt.AddDays(-3));
        discountAtOpening.EndEarly(DateOnly.FromDateTime(PurchasedAt.AddDays(-1)));
        var discountAtCompletion = CreateDiscount(product, 10, PurchasedAt);
        var organizersWallet = CreateBuyersWalletWith(1000);
        var groupPurchase = CreateGroupPurchase(product, new Share(270, null), new Share(270, null));

        _cartCheckout.PurchaseForGroup(
            groupPurchase,
            groupPurchase.OrganizerId,
            product,
            [discountAtOpening, discountAtCompletion],
            [organizersWallet, CreateFriendsWalletWith(1000), new Wallet(product.OwnerId)],
            [],
            [],
            PurchasedAt);

        groupPurchase.IsCompleted.Should().BeTrue();
        organizersWallet.Payments.Should().ContainSingle().Which.Price.Should().Be(270);
    }

    [Fact]
    public void Group_purchase_with_one_participant_without_coverage_charges_nobody()
    {
        var product = CreateGroupProduct();
        var organizersWallet = CreateBuyersWalletWith(1000);
        var friendsWallet = CreateFriendsWalletWith(100);
        var authorsWallet = new Wallet(product.OwnerId);
        var organizersGiftCard = CreateGiftCardFor(WellKnownUsers.Explorer);
        var groupPurchase = CreateGroupPurchase(product, new Share(300, organizersGiftCard.Id), new Share(300, null));

        var purchase = () => _cartCheckout.PurchaseForGroup(
            groupPurchase,
            groupPurchase.OrganizerId,
            product,
            [],
            [organizersWallet, friendsWallet, authorsWallet],
            [organizersGiftCard],
            [],
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        organizersWallet.Payments.Should().BeEmpty();
        friendsWallet.Payments.Should().BeEmpty();
        authorsWallet.SaleIncomes.Should().BeEmpty();
        organizersGiftCard.IsRedeemed.Should().BeFalse();
        groupPurchase.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void Group_purchase_with_one_participant_who_already_owns_the_tour_charges_nobody()
    {
        var product = CreateGroupProduct();
        var organizersWallet = CreateBuyersWalletWith(1000);
        var friendsWallet = CreateFriendsWalletWith(1000);
        var authorsWallet = new Wallet(product.OwnerId);
        var groupPurchase = CreateGroupPurchase(product, new Share(300, null), new Share(300, null));
        var friendsPurchase = new PurchaseToken(
            GroupFriend, product.EntityId, product.Name, PurchasedAt.AddHours(-1), product.OwnerId, product.Price);

        var purchase = () => _cartCheckout.PurchaseForGroup(
            groupPurchase,
            groupPurchase.OrganizerId,
            product,
            [],
            [organizersWallet, friendsWallet, authorsWallet],
            [],
            [friendsPurchase],
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        organizersWallet.Payments.Should().BeEmpty();
        friendsWallet.Payments.Should().BeEmpty();
        authorsWallet.SaleIncomes.Should().BeEmpty();
        groupPurchase.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void Share_is_charged_from_the_gift_card_before_the_wallet_and_the_author_gets_the_whole_group_price()
    {
        var product = CreateGroupProduct();
        var organizersWallet = CreateBuyersWalletWith(1000);
        var friendsWallet = CreateFriendsWalletWith(1000);
        var authorsWallet = new Wallet(product.OwnerId);
        var friendsGiftCard = CreateGiftCardFor(GroupFriend);
        var groupPurchase = CreateGroupPurchase(product, new Share(350, null), new Share(250, friendsGiftCard.Id));

        var tokens = _cartCheckout.PurchaseForGroup(
            groupPurchase,
            groupPurchase.OrganizerId,
            product,
            [],
            [organizersWallet, friendsWallet, authorsWallet],
            [friendsGiftCard],
            [],
            PurchasedAt);

        organizersWallet.Payments.Should().ContainSingle().Which.Price.Should().Be(350);
        friendsWallet.Payments.Should().ContainSingle().Which.Price.Should().Be(150);
        friendsGiftCard.IsRedeemed.Should().BeTrue();
        authorsWallet.Balance().Should().Be(600);
        tokens.Should().HaveCount(2);
        tokens.Single(token => token.UserId == WellKnownUsers.Explorer).PriceAfterCoupon.Should().Be(350);
        tokens.Single(token => token.UserId == GroupFriend).PriceAfterCoupon.Should().Be(250);
        tokens.Should().OnlyContain(token => token.RegularPrice == product.Price);
    }

    [Fact]
    public void Group_purchase_of_a_tour_no_longer_in_the_offer_cannot_be_completed()
    {
        var product = CreateGroupProduct();
        var organizersWallet = CreateBuyersWalletWith(1000);
        var groupPurchase = CreateGroupPurchase(product, new Share(300, null), new Share(300, null));
        product.WithdrawFromOffer();

        var purchase = () => _cartCheckout.PurchaseForGroup(
            groupPurchase,
            groupPurchase.OrganizerId,
            product,
            [],
            [organizersWallet, CreateFriendsWalletWith(1000), new Wallet(product.OwnerId)],
            [],
            [],
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        organizersWallet.Payments.Should().BeEmpty();
        groupPurchase.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void Participant_who_is_not_the_organizer_cannot_complete_the_group_purchase()
    {
        var product = CreateGroupProduct();
        var organizersWallet = CreateBuyersWalletWith(1000);
        var groupPurchase = CreateGroupPurchase(product, new Share(300, null), new Share(300, null));

        var purchase = () => _cartCheckout.PurchaseForGroup(
            groupPurchase,
            GroupFriend,
            product,
            [],
            [organizersWallet, CreateFriendsWalletWith(1000), new Wallet(product.OwnerId)],
            [],
            [],
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        organizersWallet.Payments.Should().BeEmpty();
        groupPurchase.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void Coupon_is_calculated_on_the_price_of_the_valid_tier_and_not_on_the_price_stored_in_the_cart()
    {
        var product = CreateGroupProduct();
        var cart = CreateCartWith(product);
        var tieredDiscount = CreateTieredDiscount(product);
        var coupon = new Coupon(product.OwnerId, product.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

        var cartPrice = _cartCheckout.CalculatePrice(cart, [product], [tieredDiscount], coupon, null, PurchasedAt);

        var item = cartPrice.Items.Should().ContainSingle().Which;
        item.OriginalPrice.Should().Be(210);
        item.CouponDiscount.Should().Be(21);
        item.PriceAfterCoupon.Should().Be(189);
    }

    [Fact]
    public void Ended_tiered_discount_no_longer_lowers_the_price_even_if_the_cart_still_stores_the_tier_price()
    {
        var product = CreateGroupProduct();
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(product.EntityId, product.Name, 210);
        var tieredDiscount = CreateTieredDiscount(product);
        var dayAfterTheDiscount = PurchasedAt.AddDays(6);

        var cartPrice = _cartCheckout.CalculatePrice(cart, [product], [tieredDiscount], null, null, dayAfterTheDiscount);

        cartPrice.Items.Should().ContainSingle().Which.OriginalPrice.Should().Be(300);
    }

    [Fact]
    public void Purchase_with_one_item_at_a_higher_price_than_seen_is_rejected_and_nothing_is_charged_or_used()
    {
        var tieredProduct = CreateGroupProduct();
        var otherProduct = new Product(Guid.NewGuid(), "Bački salaši", tieredProduct.OwnerId, 100, OfferedOn);
        var cart = CreateCartWith(tieredProduct, otherProduct);
        var tieredDiscount = CreateTieredDiscount(tieredProduct);
        tieredDiscount.TakeSeat(tieredProduct.Id);
        var buyersWallet = CreateBuyersWalletWith(1000);
        var authorsWallet = new Wallet(tieredProduct.OwnerId);
        var coupon = new Coupon(tieredProduct.OwnerId, tieredProduct.Id, 10, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));
        var giftCard = CreateGiftCardFor(cart.UserId);
        var seenPrices = new Dictionary<Guid, int> { [tieredProduct.EntityId] = 210, [otherProduct.EntityId] = 100 };

        var purchase = () => _cartCheckout.Purchase(
            cart,
            buyersWallet,
            [authorsWallet],
            [tieredProduct, otherProduct],
            [tieredDiscount],
            seenPrices,
            coupon,
            giftCard,
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        cart.Items.Should().HaveCount(2);
        buyersWallet.Payments.Should().BeEmpty();
        authorsWallet.SaleIncomes.Should().BeEmpty();
        tieredDiscount.TakenSeats.Should().ContainSingle();
        coupon.RedeemedByUserIds.Should().BeEmpty();
        giftCard.IsRedeemed.Should().BeFalse();
    }

    [Fact]
    public void Purchase_at_a_lower_price_than_seen_charges_the_lower_price()
    {
        var product = CreateGroupProduct();
        var cart = CreateCartWith(product);
        var buyersWallet = CreateBuyersWalletWith(1000);

        _cartCheckout.Purchase(
            cart,
            buyersWallet,
            [new Wallet(product.OwnerId)],
            [product],
            [CreateTieredDiscount(product)],
            new Dictionary<Guid, int> { [product.EntityId] = 240 },
            null,
            null,
            PurchasedAt);

        buyersWallet.Payments.Should().ContainSingle().Which.Price.Should().Be(210);
    }

    [Fact]
    public void Group_purchase_of_a_product_on_a_tiered_discount_pays_the_regular_price_and_takes_no_seats()
    {
        var product = CreateGroupProduct();
        var tieredDiscount = CreateTieredDiscount(product);
        var organizersWallet = CreateBuyersWalletWith(1000);
        var groupPurchase = CreateGroupPurchase(product, new Share(300, null), new Share(300, null));

        _cartCheckout.PurchaseForGroup(
            groupPurchase,
            groupPurchase.OrganizerId,
            product,
            [tieredDiscount],
            [organizersWallet, CreateFriendsWalletWith(1000), new Wallet(product.OwnerId)],
            [],
            [],
            PurchasedAt);

        organizersWallet.Payments.Should().ContainSingle().Which.Price.Should().Be(300);
        tieredDiscount.TakenSeats.Should().BeEmpty();
    }

    private static Product CreateGroupProduct()
    {
        return new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
    }

    private static Discount CreateDiscount(Product product, int percentage, DateTime startsAt)
    {
        var start = DateOnly.FromDateTime(startsAt);
        return new Discount(product.OwnerId, [product.Id], percentage, new DiscountPeriod(start, start.AddDays(5)), start);
    }

    // 30% for the first buyer, 20% for the next one, 10% for the rest.
    private static Discount CreateTieredDiscount(Product product)
    {
        var start = DateOnly.FromDateTime(PurchasedAt);
        return new Discount(
            product.OwnerId,
            [product.Id],
            new DiscountTiers([new(1, 30), new(1, 20)], 10),
            new DiscountPeriod(start, start.AddDays(5)),
            start);
    }

    private static GroupPurchase CreateGroupPurchase(Product product, Share organizersShare, Share friendsShare)
    {
        var openedAt = PurchasedAt.AddDays(-2);
        var groupPurchase = new GroupPurchase(
            WellKnownUsers.Explorer, product.Id, PurchasedAt.AddDays(2), organizersShare, openedAt);
        groupPurchase.AddParticipant(WellKnownUsers.Explorer, GroupFriend, isAlreadyPurchased: false, openedAt);
        groupPurchase.Contribute(GroupFriend, friendsShare, openedAt);
        return groupPurchase;
    }

    private static GiftCard CreateGiftCardFor(Guid recipientId)
    {
        return new GiftCard(WellKnownUsers.Administrator, recipientId, 100, "Srećan put!", PurchasedAt.AddDays(-3));
    }

    private static Wallet CreateFriendsWalletWith(int amount)
    {
        var wallet = new Wallet(GroupFriend);
        wallet.Deposit(WellKnownUsers.Administrator, amount, PurchasedAt.AddHours(-1));
        return wallet;
    }

    private static Cart CreateCartWith(params Product[] products)
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        foreach (var product in products)
            cart.AddItem(product.EntityId, product.Name, product.Price);
        return cart;
    }

    private static Dictionary<Guid, int> SeenPricesOf(Cart cart)
    {
        return cart.Items.ToDictionary(item => item.EntityId, item => item.Price);
    }

    private static Wallet CreateBuyersWalletWith(int amount)
    {
        var wallet = new Wallet(WellKnownUsers.Explorer);
        wallet.Deposit(WellKnownUsers.Administrator, amount, PurchasedAt.AddHours(-1));
        return wallet;
    }
}
