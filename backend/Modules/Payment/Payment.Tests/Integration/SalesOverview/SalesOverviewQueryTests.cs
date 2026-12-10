using System.Net.Http.Json;
using FluentAssertions;
using Payment.Application.Products;
using Payment.Application.SalesOverview;
using Payment.Tests.Integration.Seeds;
using Xunit;

namespace Payment.Tests.Integration.SalesOverview;

public class SalesOverviewQueryTests : BaseIntegrationTest
{
    public SalesOverviewQueryTests(PaymentApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_sees_earnings_buyers_tied_best_sellers_sold_products_and_published_products_without_sales_only_of_their_own_products()
    {
        var author = ProductSeed.SalesAuthor;
        var client = Factory.CreateClientFor(author, "explorer");
        var authorsTokens = PurchaseTokenSeed.All.Where(token => token.OwnerId == author).ToList();
        var expectedSoldProducts = authorsTokens
            .GroupBy(token => token.EntityId)
            .Select(sales => new ProductSalesDto(
                sales.Key,
                ProductSeed.All.Single(product => product.EntityId == sales.Key).Name,
                sales.Count(),
                sales.Sum(token => token.PriceAfterCoupon)))
            .ToList();
        var expectedUnsoldProducts = ProductSeed.All
            .Where(product => product.OwnerId == author
                && product.IsInOffer
                && authorsTokens.All(token => token.EntityId != product.EntityId))
            .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price));

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales/mine", JsonOptions);

        overview!.TotalEarnings.Should().Be(authorsTokens.Sum(token => token.PriceAfterCoupon));
        overview.BuyerCount.Should().Be(authorsTokens.Select(token => token.UserId).Distinct().Count());
        overview.BestSellers.Select(product => product.EntityId).Should().BeEquivalentTo(
        [
            ProductSeed.SalesAuthorsTourSoldWithAndWithoutCoupon.EntityId,
            ProductSeed.SalesAuthorsTourSoldAsOftenAsTheCouponTour.EntityId
        ]);
        overview.SoldProducts.Should().BeEquivalentTo(expectedSoldProducts);
        overview.SoldProducts.Should().Contain(product => product.EntityId == ProductSeed.SalesAuthorsWithdrawnSoldTour.EntityId);
        overview.UnsoldProducts.Should().BeEquivalentTo(expectedUnsoldProducts);
        overview.UnsoldProducts.Should().NotContain(product => product.Id == ProductSeed.SalesAuthorsWithdrawnUnsoldTour.Id);
    }

    [Fact]
    public async Task Author_without_sales_sees_no_earnings_no_buyers_no_best_seller_and_all_their_published_products_without_sales()
    {
        var author = ProductSeed.WalletlessAuthor;
        var client = Factory.CreateClientFor(author, "explorer");
        var expectedUnsoldProducts = ProductSeed.All
            .Where(product => product.OwnerId == author && product.IsInOffer)
            .Select(product => new ProductDto(product.Id, product.EntityId, product.Name, product.Price));

        var overview = await client.GetFromJsonAsync<SalesOverviewDto>("/api/payment/sales/mine", JsonOptions);

        overview!.TotalEarnings.Should().Be(0);
        overview.BuyerCount.Should().Be(0);
        overview.BestSellers.Should().BeEmpty();
        overview.SoldProducts.Should().BeEmpty();
        overview.UnsoldProducts.Should().BeEquivalentTo(expectedUnsoldProducts);
    }
}
