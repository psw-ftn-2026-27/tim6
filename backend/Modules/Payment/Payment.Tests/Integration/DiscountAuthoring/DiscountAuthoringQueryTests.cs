using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.DiscountAuthoring;
using Payment.Application.Products;
using Payment.Domain.Discounts;
using Payment.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.DiscountAuthoring;

public class DiscountAuthoringQueryTests : BaseIntegrationTest
{
    public DiscountAuthoringQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Discount_list_shows_only_the_owners_discounts_with_their_status_and_an_early_ended_discount_is_ended()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var discounts = await client.GetFromJsonAsync<PageResult<DiscountDto>>(
            "/api/payment/discounts?page=1&pageSize=100", JsonOptions);

        discounts!.Items.Should().Contain(discount =>
            discount.Id == DiscountSeed.ExplorersScheduledDiscount.Id && discount.Status == DiscountStatus.Scheduled);
        discounts.Items.Should().Contain(discount =>
            discount.Id == DiscountSeed.ExplorersActiveDiscount.Id && discount.Status == DiscountStatus.Active);
        discounts.Items.Should().Contain(discount =>
            discount.Id == DiscountSeed.ExplorersEndedDiscount.Id && discount.Status == DiscountStatus.Ended);
        discounts.Items.Should().Contain(discount =>
            discount.Id == DiscountSeed.ExplorersEndedEarlyDiscount.Id && discount.Status == DiscountStatus.Ended);
        discounts.Items.Should().NotContain(discount => discount.Id == DiscountSeed.SecondExplorersScheduledDiscount.Id);
    }

    [Fact]
    public async Task Owners_products_withdrawn_from_the_offer_are_not_offered_in_the_form()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var products = await client.GetFromJsonAsync<List<ProductDto>>(
            "/api/payment/discounts/products", JsonOptions);

        products.Should().Contain(product => product.Id == ProductSeed.FreeTourInOffer.Id);
        products.Should().Contain(product => product.Id == ProductSeed.PaidTourInOffer.Id);
        products.Should().NotContain(product => product.Id == ProductSeed.ExplorersWithdrawnTour.Id);
    }
}
