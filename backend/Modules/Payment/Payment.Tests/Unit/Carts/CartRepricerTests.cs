using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Carts;

public class CartRepricerTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private static readonly DateOnly OfferedOn = new(2026, 10, 1);

    private readonly CartRepricer _cartRepricer = new();

    [Fact]
    public void Starting_a_discount_gives_its_products_items_the_discounted_price_and_leaves_other_items_unchanged()
    {
        var discountedProduct = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var otherProduct = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.SecondExplorer, 100, OfferedOn);
        var discount = CreateDiscountOn(discountedProduct);
        var cart = CreateCartWith(discountedProduct, otherProduct);

        _cartRepricer.StartDiscount(discount, [discountedProduct, otherProduct], [cart]);

        PriceOf(cart, discountedProduct).Should().Be(discount.PriceFor(discountedProduct.Id, discountedProduct.Price));
        PriceOf(cart, otherProduct).Should().Be(otherProduct.Price);
    }

    [Fact]
    public void Ending_a_discount_returns_the_regular_price_to_its_products_items_and_leaves_other_items_unchanged()
    {
        var discountedProduct = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);
        var otherProduct = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.SecondExplorer, 100, OfferedOn);
        var cart = new Cart(WellKnownUsers.Explorer);
        cart.AddItem(discountedProduct.EntityId, discountedProduct.Name, 255);
        cart.AddItem(otherProduct.EntityId, otherProduct.Name, 90);

        _cartRepricer.EndDiscount([discountedProduct], [cart]);

        PriceOf(cart, discountedProduct).Should().Be(discountedProduct.Price);
        PriceOf(cart, otherProduct).Should().Be(90);
    }

    private static Discount CreateDiscountOn(Product product)
    {
        return new Discount(product.OwnerId, [product.Id], 15, new DiscountPeriod(Today, Today.AddDays(3)), Today);
    }

    private static Cart CreateCartWith(params Product[] products)
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        foreach (var product in products)
            cart.AddItem(product.EntityId, product.Name, product.Price);
        return cart;
    }

    private static int PriceOf(Cart cart, Product product)
    {
        return cart.Items.Single(item => item.EntityId == product.EntityId).Price;
    }
}
