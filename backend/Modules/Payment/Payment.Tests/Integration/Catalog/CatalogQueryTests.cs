using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Catalog;
using Payment.Application.Products;
using Payment.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.Catalog;

public class CatalogQueryTests : BaseIntegrationTest
{
    public CatalogQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Offer_shows_the_name_and_price_of_products_in_offer_and_not_the_withdrawn_product()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>("/api/payment/products/offer", JsonOptions);

        offer!.Items.Should().ContainEquivalentOf(new ProductDto(ProductSeed.FreeTourInOffer.Id, ProductSeed.FreeTourInOffer.EntityId, ProductSeed.FreeTourInOffer.Name, ProductSeed.FreeTourInOffer.Price));
        offer.Items.Should().ContainEquivalentOf(new ProductDto(ProductSeed.PaidTourInOffer.Id, ProductSeed.PaidTourInOffer.EntityId, ProductSeed.PaidTourInOffer.Name, ProductSeed.PaidTourInOffer.Price));
        offer.Items.Should().NotContain(product => product.Id == ProductSeed.WithdrawnTour.Id);
    }

    [Fact]
    public async Task Only_discounted_offer_holds_exactly_the_products_on_an_active_discount()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>(
            "/api/payment/products/offer?onlyDiscounted=true&pageSize=100", JsonOptions);

        offer!.Items.Should().Contain(product => product.Id == ProductSeed.PaidTourInOffer.Id);
        offer.Items.Should().Contain(product => product.Id == ProductSeed.WalletlessAuthorsOddPricedTourInOffer.Id);
        offer.Items.Should().NotContain(product => product.Id == ProductSeed.FreeTourInOffer.Id);
        offer.Items.Should().NotContain(product => product.Id == ProductSeed.SecondExplorersTourInOffer.Id);
        offer.Items.Should().NotContain(product => product.Id == ProductSeed.WalletlessAuthorsTourInOffer.Id);
        offer.Items.Should().NotContain(product => product.Id == ProductSeed.WalletlessAuthorsSecondTourInOffer.Id);
        offer.Items.Should().NotContain(product => product.Id == ProductSeed.WithdrawnTour.Id);
    }

    [Fact]
    public async Task Product_on_an_active_discount_shows_the_new_price_rounded_down_and_the_percentage_and_other_products_only_their_price()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>(
            "/api/payment/products/offer?pageSize=100", JsonOptions);

        offer!.Items.Should().ContainEquivalentOf(new OfferProductDto(
            ProductSeed.WalletlessAuthorsOddPricedTourInOffer.Id,
            ProductSeed.WalletlessAuthorsOddPricedTourInOffer.EntityId,
            ProductSeed.WalletlessAuthorsOddPricedTourInOffer.Name,
            199,
            139,
            30,
            []));
        offer.Items.Should().ContainEquivalentOf(new OfferProductDto(
            ProductSeed.FreeTourInOffer.Id,
            ProductSeed.FreeTourInOffer.EntityId,
            ProductSeed.FreeTourInOffer.Name,
            ProductSeed.FreeTourInOffer.Price,
            null,
            null,
            []));
        offer.Items.Should().ContainEquivalentOf(new OfferProductDto(
            ProductSeed.SecondExplorersTourInOffer.Id,
            ProductSeed.SecondExplorersTourInOffer.EntityId,
            ProductSeed.SecondExplorersTourInOffer.Name,
            ProductSeed.SecondExplorersTourInOffer.Price,
            null,
            null,
            []));
    }

    [Fact]
    public async Task Tour_on_a_tiered_discount_shows_the_price_and_percentage_of_the_valid_tier()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tourWithFullFirstTier = ProductSeed.TourWithFullFirstTier;
        var tourWithAllTiersFull = ProductSeed.TourWithAllTiersFull;

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>(
            "/api/payment/products/offer?pageSize=100", JsonOptions);

        offer!.Items.Should().ContainEquivalentOf(new OfferProductDto(
            tourWithFullFirstTier.Id, tourWithFullFirstTier.EntityId, tourWithFullFirstTier.Name, 100, 80, 20, []));
        offer.Items.Should().ContainEquivalentOf(new OfferProductDto(
            tourWithAllTiersFull.Id, tourWithAllTiersFull.EntityId, tourWithAllTiersFull.Name, 300, 270, 10, []));
    }

    [Fact]
    public async Task Offer_ordered_by_discount_puts_the_larger_discount_first_and_products_without_a_discount_last()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>(
            "/api/payment/products/offer?orderByDiscount=true&pageSize=100", JsonOptions);

        var ids = offer!.Items.Select(product => product.Id).ToList();
        ids.IndexOf(ProductSeed.WalletlessAuthorsOddPricedTourInOffer.Id).Should().BeLessThan(ids.IndexOf(ProductSeed.PaidTourInOffer.Id));
        ids.IndexOf(ProductSeed.PaidTourInOffer.Id).Should().BeLessThan(ids.IndexOf(ProductSeed.FreeTourInOffer.Id));
        ids.IndexOf(ProductSeed.PaidTourInOffer.Id).Should().BeLessThan(ids.IndexOf(ProductSeed.SecondExplorersTourInOffer.Id));
        ids.IndexOf(ProductSeed.PaidTourInOffer.Id).Should().BeLessThan(ids.IndexOf(ProductSeed.WalletlessAuthorsTourInOffer.Id));
    }

    [Fact]
    public async Task Tour_with_a_group_price_shows_the_better_price_per_person_for_each_group_size_and_other_tours_show_none()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>(
            "/api/payment/products/offer?pageSize=100", JsonOptions);

        // The regular price is 200 EC and the active discount lowers it to 160 EC, which beats the 10% tier.
        offer!.Items.Single(product => product.Id == ProductSeed.DiscountedTourWithGroupPrice.Id)
            .GroupPrices.Should().Equal(new OfferGroupPriceDto(3, 160), new OfferGroupPriceDto(5, 140));
        offer.Items.Single(product => product.Id == ProductSeed.TourWithoutGroupPrice.Id)
            .GroupPrices.Should().BeEmpty();
    }

    [Fact]
    public async Task Tiered_discount_does_not_lower_the_group_price_in_the_offer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var offer = await client.GetFromJsonAsync<PageResult<OfferProductDto>>(
            "/api/payment/products/offer?pageSize=100", JsonOptions);

        // The valid tier lowers the regular price of 180 EC to 90 EC, but only for a buyer who buys alone.
        var product = offer!.Items.Single(product => product.Id == ProductSeed.SecondExplorersTourWithGroupPrice.Id);
        product.DiscountedPrice.Should().Be(90);
        product.GroupPrices.Should().Equal(new OfferGroupPriceDto(2, 171));
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_the_offer()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/payment/products/offer");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
