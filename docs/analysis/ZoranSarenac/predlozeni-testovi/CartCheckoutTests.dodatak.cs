    [Fact]
    public void Tiered_discount_does_not_change_the_price_of_a_product_that_is_not_on_it()
    {
        var tieredProduct = CreateGroupProduct();
        var otherProduct = new Product(Guid.NewGuid(), "Bački salaši", tieredProduct.OwnerId, 100, OfferedOn);
        var cart = CreateCartWith(tieredProduct, otherProduct);

        var cartPrice = _cartCheckout.CalculatePrice(
            cart, [tieredProduct, otherProduct], [CreateTieredDiscount(tieredProduct)], null, null, PurchasedAt);

        var otherItem = cartPrice.Items.Single(item => item.EntityId == otherProduct.EntityId);
        otherItem.OriginalPrice.Should().Be(100);
        otherItem.TierPercentage.Should().BeNull();
        otherItem.RemainingSeats.Should().BeNull();
    }

    [Fact]
    public void Purchase_at_a_higher_price_than_seen_is_rejected_even_if_the_coupon_lowers_it_below_the_seen_price()
    {
        var product = CreateGroupProduct();
        var cart = CreateCartWith(product);
        var tieredDiscount = CreateTieredDiscount(product);
        tieredDiscount.TakeSeat(product.Id);
        var buyersWallet = CreateBuyersWalletWith(1000);
        var coupon = new Coupon(product.OwnerId, product.Id, 20, PurchasedAt.AddDays(1), PurchasedAt.AddDays(-1));

        var purchase = () => _cartCheckout.Purchase(
            cart,
            buyersWallet,
            [new Wallet(product.OwnerId)],
            [product],
            [tieredDiscount],
            new Dictionary<Guid, int> { [product.EntityId] = 210 },
            coupon,
            null,
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        buyersWallet.Payments.Should().BeEmpty();
    }

    [Fact]
    public void Purchase_with_an_item_whose_price_the_buyer_has_not_seen_is_rejected()
    {
        var seenProduct = CreateGroupProduct();
        var unseenProduct = new Product(Guid.NewGuid(), "Bački salaši", seenProduct.OwnerId, 100, OfferedOn);
        var cart = CreateCartWith(seenProduct, unseenProduct);
        var buyersWallet = CreateBuyersWalletWith(1000);

        var purchase = () => _cartCheckout.Purchase(
            cart,
            buyersWallet,
            [new Wallet(seenProduct.OwnerId)],
            [seenProduct, unseenProduct],
            [],
            new Dictionary<Guid, int> { [seenProduct.EntityId] = 300 },
            null,
            null,
            PurchasedAt);

        purchase.Should().Throw<DomainException>();
        buyersWallet.Payments.Should().BeEmpty();
    }
