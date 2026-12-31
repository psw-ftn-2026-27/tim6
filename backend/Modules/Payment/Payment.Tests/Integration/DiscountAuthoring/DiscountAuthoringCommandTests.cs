using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.DiscountAuthoring;
using Payment.Domain.Discounts;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.DiscountAuthoring;

public class DiscountAuthoringCommandTests : BaseIntegrationTest
{
    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    public DiscountAuthoringCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Owner_creates_a_discount_that_is_stored_with_the_chosen_products_percentage_and_period()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveDiscountDto(
            [ProductSeed.FreeTourInOffer.Id, ProductSeed.PaidTourInOffer.Id], 25, Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var discountId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore + 1);
        var stored = assertContext.Discounts.Single(discount => discount.Id == discountId);
        stored.OwnerId.Should().Be(WellKnownUsers.Explorer);
        stored.ProductIds.Should().BeEquivalentTo([ProductSeed.FreeTourInOffer.Id, ProductSeed.PaidTourInOffer.Id]);
        stored.Percentage.Should().Be(25);
        stored.Period.Start.Should().Be(Today.AddDays(5));
        stored.Period.End.Should().Be(Today.AddDays(9));
    }

    [Fact]
    public async Task Discount_starting_in_the_past_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveDiscountDto([ProductSeed.FreeTourInOffer.Id], 25, Today.AddDays(-1), Today.AddDays(1));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore);
    }

    [Fact]
    public async Task New_discount_with_a_product_already_discounted_in_an_overlapping_period_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveDiscountDto([ProductSeed.FreeTourInOffer.Id], 25, Today.AddDays(12), Today.AddDays(13));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore);
    }

    [Fact]
    public async Task New_discount_with_another_owners_product_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveDiscountDto([ProductSeed.SecondExplorersTourInOffer.Id], 25, Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore);
    }

    [Fact]
    public async Task New_discount_with_a_product_withdrawn_from_the_offer_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveDiscountDto([ProductSeed.ExplorersWithdrawnTour.Id], 25, Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_discount()
    {
        var client = Factory.CreateClient();
        var dto = new SaveDiscountDto([ProductSeed.FreeTourInOffer.Id], 25, Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_create_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveDiscountDto([ProductSeed.FreeTourInOffer.Id], 25, Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Owner_changes_a_scheduled_discount_and_it_is_stored_with_the_new_products_percentage_and_period()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ExplorersScheduledDiscount.Id;
        var dto = new SaveDiscountDto([ProductSeed.PaidTourInOffer.Id], 40, Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{discountId}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == discountId);
        stored.ProductIds.Should().BeEquivalentTo([ProductSeed.PaidTourInOffer.Id]);
        stored.Percentage.Should().Be(40);
        stored.Period.Start.Should().Be(Today.AddDays(6));
        stored.Period.End.Should().Be(Today.AddDays(9));
    }

    [Fact]
    public async Task Active_discount_cannot_be_changed_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersActiveDiscount;
        var dto = new SaveDiscountDto([ProductSeed.PaidTourInOffer.Id], 40, Today.AddDays(30), Today.AddDays(32));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.Percentage.Should().Be(seeded.Percentage);
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Changed_discount_with_a_product_already_discounted_in_an_overlapping_period_is_rejected_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledDiscount;
        var dto = new SaveDiscountDto([ProductSeed.PaidTourInOffer.Id], 40, Today.AddDays(1), Today.AddDays(4));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Percentage.Should().Be(seeded.Percentage);
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Changed_discount_with_another_owners_product_is_rejected_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledDiscount;
        var dto = new SaveDiscountDto([ProductSeed.SecondExplorersTourInOffer.Id], 40, Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Percentage.Should().Be(seeded.Percentage);
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Changed_discount_with_a_product_withdrawn_from_the_offer_is_rejected_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledDiscount;
        var dto = new SaveDiscountDto([ProductSeed.ExplorersWithdrawnTour.Id], 40, Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Percentage.Should().Be(seeded.Percentage);
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Another_owners_discount_cannot_be_changed_and_behaves_as_if_it_did_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledDiscount;
        var dto = new SaveDiscountDto([ProductSeed.SecondExplorersTourInOffer.Id], 40, Today.AddDays(20), Today.AddDays(22));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Percentage.Should().Be(seeded.Percentage);
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_discount()
    {
        var client = Factory.CreateClient();
        var dto = new SaveDiscountDto([ProductSeed.PaidTourInOffer.Id], 40, Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{DiscountSeed.ExplorersScheduledDiscount.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_change_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveDiscountDto([ProductSeed.PaidTourInOffer.Id], 40, Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{DiscountSeed.ExplorersScheduledDiscount.Id}", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Owner_deletes_a_scheduled_discount_and_it_is_gone()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ExplorersScheduledDiscount.Id;

        var response = await client.DeleteAsync($"/api/payment/discounts/{discountId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().NotContain(discount => discount.Id == discountId);
    }

    [Fact]
    public async Task Active_discount_cannot_be_deleted_and_stays_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ExplorersActiveDiscount.Id;

        var response = await client.DeleteAsync($"/api/payment/discounts/{discountId}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().Contain(discount => discount.Id == discountId);
    }

    [Fact]
    public async Task Another_owners_discount_cannot_be_deleted_and_behaves_as_if_it_did_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var discountId = DiscountSeed.ExplorersScheduledDiscount.Id;

        var response = await client.DeleteAsync($"/api/payment/discounts/{discountId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().Contain(discount => discount.Id == discountId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_delete_a_discount()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ExplorersScheduledDiscount.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_delete_a_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/payment/discounts/{DiscountSeed.ExplorersScheduledDiscount.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Owner_ends_an_active_discount_early_and_its_period_ends_today()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ExplorersActiveDiscount.Id;

        var response = await client.PostAsync($"/api/payment/discounts/{discountId}/end-early", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == discountId);
        stored.IsEndedEarly.Should().BeTrue();
        stored.Period.End.Should().Be(Today);
    }

    [Fact]
    public async Task Ending_a_discount_early_puts_the_regular_price_back_on_its_products_in_carts_at_once()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var cartId = CartSeed.DiscountedTourBuyersCartWithTourOnActiveDiscount.Id;
        var product = ProductSeed.PaidTourInOffer;

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ExplorersActiveDiscount.Id}/end-early", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var item = assertContext.Carts.Single(cart => cart.Id == cartId).Items
            .Single(item => item.EntityId == product.EntityId);
        item.Price.Should().Be(product.Price);
        item.IsPriceChanged.Should().BeTrue();
    }

    [Fact]
    public async Task Scheduled_discount_cannot_be_ended_early_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledDiscount;

        var response = await client.PostAsync($"/api/payment/discounts/{seeded.Id}/end-early", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.IsEndedEarly.Should().BeFalse();
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Another_owners_discount_cannot_be_ended_early_and_behaves_as_if_it_did_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var seeded = DiscountSeed.ExplorersActiveDiscount;

        var response = await client.PostAsync($"/api/payment/discounts/{seeded.Id}/end-early", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.IsEndedEarly.Should().BeFalse();
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Anonymous_user_cannot_end_a_discount_early()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ExplorersActiveDiscount.Id}/end-early", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_end_a_discount_early()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/payment/discounts/{DiscountSeed.ExplorersActiveDiscount.Id}/end-early", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Owner_creates_a_tiered_discount_that_is_stored_with_its_tiers_in_order_and_the_remaining_percentage()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.FreeTourInOffer.Id, ProductSeed.PaidTourInOffer.Id],
            new DiscountTiersDto([new(3, 30), new(10, 25), new(5, 15)], 5),
            Today.AddDays(5),
            Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var discountId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore + 1);
        var stored = assertContext.Discounts.Single(discount => discount.Id == discountId);
        stored.OwnerId.Should().Be(WellKnownUsers.Explorer);
        stored.ProductIds.Should().BeEquivalentTo([ProductSeed.FreeTourInOffer.Id, ProductSeed.PaidTourInOffer.Id]);
        stored.Percentage.Should().BeNull();
        stored.Tiers!.Items.Should().Equal(new DiscountTier(3, 30), new DiscountTier(10, 25), new DiscountTier(5, 15));
        stored.Tiers.RemainingPercentage.Should().Be(5);
        stored.Period.Start.Should().Be(Today.AddDays(5));
        stored.Period.End.Should().Be(Today.AddDays(9));
    }

    [Fact]
    public async Task New_tiered_discount_with_a_product_already_discounted_in_an_overlapping_period_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var discountCountBefore = arrangeContext.Discounts.Count();
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.FreeTourInOffer.Id], new DiscountTiersDto([new(3, 30)], 5), Today.AddDays(12), Today.AddDays(13));

        var response = await client.PostAsJsonAsync("/api/payment/discounts/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Discounts.Should().HaveCount(discountCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_create_a_tiered_discount()
    {
        var client = Factory.CreateClient();
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.FreeTourInOffer.Id], new DiscountTiersDto([new(3, 30)], 5), Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_create_a_tiered_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.FreeTourInOffer.Id], new DiscountTiersDto([new(3, 30)], 5), Today.AddDays(5), Today.AddDays(9));

        var response = await client.PostAsJsonAsync("/api/payment/discounts/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Owner_changes_a_scheduled_tiered_discount_and_it_is_stored_with_the_new_tiers_and_remaining_percentage()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discountId = DiscountSeed.ExplorersScheduledTieredDiscount.Id;
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.PaidTourInOffer.Id],
            new DiscountTiersDto([new(4, 60), new(2, 45)], 15),
            Today.AddDays(6),
            Today.AddDays(9));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{discountId}/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == discountId);
        stored.ProductIds.Should().BeEquivalentTo([ProductSeed.PaidTourInOffer.Id]);
        stored.Percentage.Should().BeNull();
        stored.Tiers!.Items.Should().Equal(new DiscountTier(4, 60), new DiscountTier(2, 45));
        stored.Tiers.RemainingPercentage.Should().Be(15);
        stored.Period.Start.Should().Be(Today.AddDays(6));
        stored.Period.End.Should().Be(Today.AddDays(9));
    }

    [Fact]
    public async Task Changed_tiered_discount_with_a_product_already_discounted_in_an_overlapping_period_is_rejected_and_stays_as_it_was()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledTieredDiscount;
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.PaidTourInOffer.Id], new DiscountTiersDto([new(4, 60)], 15), Today.AddDays(1), Today.AddDays(4));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Tiers!.Items.Should().Equal(seeded.Tiers!.Items);
        stored.Tiers.RemainingPercentage.Should().Be(seeded.Tiers.RemainingPercentage);
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Another_owners_discount_cannot_get_tiers_and_behaves_as_if_it_did_not_exist()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledDiscount;
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.SecondExplorersTourInOffer.Id], new DiscountTiersDto([new(4, 60)], 15), Today.AddDays(20), Today.AddDays(22));

        var response = await client.PutAsJsonAsync($"/api/payment/discounts/{seeded.Id}/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        var stored = assertContext.Discounts.Single(discount => discount.Id == seeded.Id);
        stored.ProductIds.Should().BeEquivalentTo(seeded.ProductIds);
        stored.Percentage.Should().Be(seeded.Percentage);
        stored.Tiers.Should().BeNull();
        stored.Period.Should().Be(seeded.Period);
    }

    [Fact]
    public async Task Anonymous_user_cannot_change_a_tiered_discount()
    {
        var client = Factory.CreateClient();
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.PaidTourInOffer.Id], new DiscountTiersDto([new(4, 60)], 15), Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync(
            $"/api/payment/discounts/{DiscountSeed.ExplorersScheduledTieredDiscount.Id}/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_change_a_tiered_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SaveTieredDiscountDto(
            [ProductSeed.PaidTourInOffer.Id], new DiscountTiersDto([new(4, 60)], 15), Today.AddDays(6), Today.AddDays(9));

        var response = await client.PutAsJsonAsync(
            $"/api/payment/discounts/{DiscountSeed.ExplorersScheduledTieredDiscount.Id}/tiered", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
