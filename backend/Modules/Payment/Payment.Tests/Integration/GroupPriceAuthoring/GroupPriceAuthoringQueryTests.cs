using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.GroupPriceAuthoring;
using Payment.Application.Products;
using Payment.Tests.Integration.Seeds;
using Xunit;

namespace Payment.Tests.Integration.GroupPriceAuthoring;

public class GroupPriceAuthoringQueryTests : BaseIntegrationTest
{
    public GroupPriceAuthoringQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Group_price_list_shows_only_the_authors_tours_with_a_scale_including_the_withdrawn_one()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");

        var groupPrices = await client.GetFromJsonAsync<List<ProductGroupPricesDto>>(
            "/api/payment/products/group-prices", JsonOptions);

        groupPrices.Should().BeEquivalentTo(
        [
            new ProductGroupPricesDto(
                ProductSeed.DiscountedTourWithGroupPrice.Id,
                ProductSeed.DiscountedTourWithGroupPrice.Name,
                [new(3, 10), new(5, 30)]),
            new ProductGroupPricesDto(
                ProductSeed.WithdrawnTourWithGroupPrice.Id,
                ProductSeed.WithdrawnTourWithGroupPrice.Name,
                [new(4, 25)])
        ]);
    }

    [Fact]
    public async Task Tours_to_choose_from_are_only_the_authors_tours_in_the_offer_without_a_scale()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");

        var products = await client.GetFromJsonAsync<List<ProductDto>>(
            "/api/payment/products/without-group-price", JsonOptions);

        products.Should().ContainSingle().Which.Id.Should().Be(ProductSeed.TourWithoutGroupPrice.Id);
    }
}
