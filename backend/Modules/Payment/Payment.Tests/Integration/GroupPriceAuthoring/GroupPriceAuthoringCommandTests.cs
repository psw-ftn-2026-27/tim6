using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.GroupPriceAuthoring;
using Payment.Domain.Products;
using Payment.Infrastructure.Persistence;
using Payment.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Integration.GroupPriceAuthoring;

public class GroupPriceAuthoringCommandTests : BaseIntegrationTest
{
    public GroupPriceAuthoringCommandTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_sets_a_scale_on_a_tour_without_one_and_it_is_stored()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        var productId = ProductSeed.TourWithoutGroupPrice.Id;
        var dto = new SetGroupPriceScaleDto([new(6, 25), new(3, 15)]);

        var response = await client.PutAsJsonAsync(ScaleUrl(productId), dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Single(product => product.Id == productId)
            .GroupPriceScale!.Tiers.Should().Equal(new GroupPriceTier(3, 15), new GroupPriceTier(6, 25));
    }

    [Fact]
    public async Task New_scale_replaces_the_whole_existing_scale_of_the_tour()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        var productId = ProductSeed.DiscountedTourWithGroupPrice.Id;
        var dto = new SetGroupPriceScaleDto([new(4, 40)]);

        var response = await client.PutAsJsonAsync(ScaleUrl(productId), dto);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Single(product => product.Id == productId)
            .GroupPriceScale!.Tiers.Should().Equal(new GroupPriceTier(4, 40));
    }

    [Fact]
    public async Task Invalid_scale_is_rejected_and_the_tour_keeps_its_scale()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        var seeded = ProductSeed.DiscountedTourWithGroupPrice;
        var dto = new SetGroupPriceScaleDto([new(3, 20), new(5, 10)]);

        var response = await client.PutAsJsonAsync(ScaleUrl(seeded.Id), dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Single(product => product.Id == seeded.Id)
            .GroupPriceScale!.Tiers.Should().Equal(seeded.GroupPriceScale!.Tiers);
    }

    [Fact]
    public async Task Scale_cannot_be_set_on_a_tour_that_does_not_exist()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var scaleCountBefore = arrangeContext.Products.Count(product => product.GroupPriceScale != null);
        var dto = new SetGroupPriceScaleDto([new(3, 15)]);

        var response = await client.PutAsJsonAsync(ScaleUrl(Guid.NewGuid()), dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Count(product => product.GroupPriceScale != null).Should().Be(scaleCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_set_a_scale()
    {
        var client = Factory.CreateClient();
        var dto = new SetGroupPriceScaleDto([new(3, 15)]);

        var response = await client.PutAsJsonAsync(ScaleUrl(ProductSeed.TourWithoutGroupPrice.Id), dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_set_a_scale()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var dto = new SetGroupPriceScaleDto([new(3, 15)]);

        var response = await client.PutAsJsonAsync(ScaleUrl(ProductSeed.TourWithoutGroupPrice.Id), dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_removes_the_scale_and_the_tour_no_longer_has_one()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        var productId = ProductSeed.DiscountedTourWithGroupPrice.Id;

        var response = await client.DeleteAsync(ScaleUrl(productId));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Single(product => product.Id == productId).GroupPriceScale.Should().BeNull();
    }

    [Fact]
    public async Task Another_authors_scale_cannot_be_removed_and_stays_stored()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        var seeded = ProductSeed.SecondExplorersTourWithGroupPrice;

        var response = await client.DeleteAsync(ScaleUrl(seeded.Id));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Single(product => product.Id == seeded.Id)
            .GroupPriceScale!.Tiers.Should().Equal(seeded.GroupPriceScale!.Tiers);
    }

    [Fact]
    public async Task Scale_of_a_tour_that_does_not_exist_cannot_be_removed()
    {
        var client = Factory.CreateClientFor(ProductSeed.GroupPriceAuthor, "explorer");
        using var arrangeContext = Factory.CreateContext<PaymentDbContext>();
        var scaleCountBefore = arrangeContext.Products.Count(product => product.GroupPriceScale != null);

        var response = await client.DeleteAsync(ScaleUrl(Guid.NewGuid()));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<PaymentDbContext>();
        assertContext.Products.Count(product => product.GroupPriceScale != null).Should().Be(scaleCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_remove_a_scale()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync(ScaleUrl(ProductSeed.DiscountedTourWithGroupPrice.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_remove_a_scale()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync(ScaleUrl(ProductSeed.DiscountedTourWithGroupPrice.Id));

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private static string ScaleUrl(Guid productId) => $"/api/payment/products/{productId}/group-price-scale";
}
