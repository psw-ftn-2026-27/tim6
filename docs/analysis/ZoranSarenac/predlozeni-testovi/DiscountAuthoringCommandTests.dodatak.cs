    [Fact]
    public async Task New_tiered_discount_with_another_owners_product_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.SecondExplorersTourInOffer.Id], new DiscountTiersDto([new(3, 30)], 5), Today.AddDays(20), Today.AddDays(22));

        var response = await client.PostAsJsonAsync("/api/payment/discounts/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore);
    }

    [Fact]
    public async Task Changed_tiered_discount_with_another_owners_product_is_rejected_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledTieredDiscount;
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.SecondExplorersTourInOffer.Id], new DiscountTiersDto([new(4, 60)], 15), Today.AddDays(20), Today.AddDays(22));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Tiers!.Items.Should().Equal(seeded.Tiers!.Items);
        stored.Tiers.RemainingPercentage.Should().Be(seeded.Tiers.RemainingPercentage);
        stored.Period.Should().Be(seeded.Period);
    }
