using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Carts;

public class CartFillerTests
{
    private static readonly DateOnly OfferedOn = new(2026, 10, 1);
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly CartFiller _cartFiller = new();

    [Fact]
    public void Product_that_is_not_in_the_offer_cannot_be_added_to_the_cart()
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = new Product(Guid.NewGuid(), "Bački salaši", WellKnownUsers.SecondExplorer, 150, OfferedOn);
        product.WithdrawFromOffer();

        var addition = () => _cartFiller.AddProduct(cart, product, [], Today, false);

        addition.Should().Throw<DomainException>();
    }

    [Fact]
    public void Product_the_buyer_already_purchased_cannot_be_added_to_the_cart()
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);

        var addition = () => _cartFiller.AddProduct(cart, product, [], Today, true);

        addition.Should().Throw<DomainException>();
        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public void Product_on_an_active_discount_enters_the_cart_at_the_discounted_price()
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = CreateProduct();
        var discount = CreateDiscount(product, Today.AddDays(-1), Today.AddDays(2));

        _cartFiller.AddProduct(cart, product, [discount], Today, false);

        cart.Items.Should().ContainSingle().Which.Price.Should().Be(discount.PriceFor(product.Id, product.Price));
    }

    [Theory]
    [InlineData(1, 3)]
    [InlineData(-5, -1)]
    public void Product_with_a_scheduled_or_ended_discount_enters_the_cart_at_the_regular_price(
        int startInDays,
        int endInDays)
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = CreateProduct();
        var discount = CreateDiscount(product, Today.AddDays(startInDays), Today.AddDays(endInDays));

        _cartFiller.AddProduct(cart, product, [discount], Today, false);

        cart.Items.Should().ContainSingle().Which.Price.Should().Be(product.Price);
    }

    [Fact]
    public void Product_with_a_discount_ended_early_enters_the_cart_at_the_regular_price()
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = CreateProduct();
        var discount = CreateDiscount(product, Today.AddDays(-1), Today.AddDays(2));
        discount.EndEarly(Today.AddDays(-1));

        _cartFiller.AddProduct(cart, product, [discount], Today, false);

        cart.Items.Should().ContainSingle().Which.Price.Should().Be(product.Price);
    }

    private static Product CreateProduct()
    {
        return new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
    }

    private static Discount CreateDiscount(Product product, DateOnly start, DateOnly end)
    {
        return new Discount(product.OwnerId, [product.Id], 15, new DiscountPeriod(start, end), start);
    }
}
