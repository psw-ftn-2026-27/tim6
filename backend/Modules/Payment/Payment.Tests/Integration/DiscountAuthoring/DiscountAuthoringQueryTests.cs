using System.Net;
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

    [Fact]
    public async Task Owner_gets_the_report_of_an_ended_discount_with_its_percentage_both_periods_and_a_row_per_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var discount = DiscountSeed.ExplorersEndedDiscount;
        var precedingPeriod = discount.Period.Preceding();

        var report = await client.GetFromJsonAsync<DiscountReportDto>(
            $"/api/payment/discounts/{discount.Id}/report", JsonOptions);

        report!.Percentage.Should().Be(discount.Percentage);
        report.Start.Should().Be(discount.Period.Start);
        report.End.Should().Be(discount.Period.End);
        report.PrecedingStart.Should().Be(precedingPeriod.Start);
        report.PrecedingEnd.Should().Be(precedingPeriod.End);
        report.Products.Select(row => row.ProductId).Should().BeEquivalentTo(discount.ProductIds);
        report.Products.Should().Contain(row =>
            row.ProductId == ProductSeed.PaidTourInOffer.Id && row.Name == ProductSeed.PaidTourInOffer.Name);
    }

    [Fact]
    public async Task Report_counts_each_products_own_sales_inside_each_period_and_marks_only_the_product_offered_during_the_preceding_period()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var report = await client.GetFromJsonAsync<DiscountReportDto>(
            $"/api/payment/discounts/{DiscountSeed.ExplorersEndedDiscountOnTwoTours.Id}/report", JsonOptions);

        var longOfferedRow = report!.Products.Single(row => row.ProductId == ProductSeed.ExplorersLongOfferedTour.Id);
        longOfferedRow.SalesDuringDiscount.Should().Be(2);
        longOfferedRow.SalesBeforeDiscount.Should().Be(2);
        longOfferedRow.IsComparisonIncomplete.Should().BeFalse();
        var recentlyOfferedRow = report.Products.Single(row => row.ProductId == ProductSeed.ExplorersTourOfferedFifteenDaysAgo.Id);
        recentlyOfferedRow.SalesDuringDiscount.Should().Be(2);
        recentlyOfferedRow.SalesBeforeDiscount.Should().Be(1);
        recentlyOfferedRow.IsComparisonIncomplete.Should().BeTrue();
    }

    [Fact]
    public async Task Report_of_a_discount_that_has_not_ended_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.ExplorersActiveDiscount.Id}/report");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Report_of_another_owners_discount_is_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.GetAsync($"/api/payment/discounts/{DiscountSeed.ExplorersEndedDiscount.Id}/report");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Discount_list_shows_the_tiers_in_order_and_the_remaining_percentage_of_a_tiered_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersScheduledTieredDiscount;

        var discounts = await client.GetFromJsonAsync<PageResult<DiscountDto>>(
            "/api/payment/discounts?page=1&pageSize=100", JsonOptions);

        var listed = discounts!.Items.Single(discount => discount.Id == seeded.Id);
        listed.Percentage.Should().BeNull();
        listed.Tiers.Should().BeEquivalentTo(DiscountTiersDto.From(seeded.Tiers), options => options.WithStrictOrdering());
    }

    [Fact]
    public async Task Report_of_an_ended_tiered_discount_shows_its_tiers_in_order_and_the_remaining_percentage()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var seeded = DiscountSeed.ExplorersEndedTieredDiscount;

        var report = await client.GetFromJsonAsync<DiscountReportDto>(
            $"/api/payment/discounts/{seeded.Id}/report", JsonOptions);

        report!.Percentage.Should().BeNull();
        report.Tiers.Should().BeEquivalentTo(DiscountTiersDto.From(seeded.Tiers), options => options.WithStrictOrdering());
    }
}
