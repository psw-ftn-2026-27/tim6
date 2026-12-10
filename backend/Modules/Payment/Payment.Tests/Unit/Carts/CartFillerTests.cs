using FluentAssertions;
using Payment.Domain.Carts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Carts;

public class CartFillerTests
{
    private static readonly DateOnly OfferedOn = new(2026, 10, 1);
    private readonly CartFiller _cartFiller = new();

    [Fact]
    public void Product_that_is_not_in_the_offer_cannot_be_added_to_the_cart()
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = new Product(Guid.NewGuid(), "Bački salaši", WellKnownUsers.SecondExplorer, 150, OfferedOn);
        product.WithdrawFromOffer();

        var addition = () => _cartFiller.AddProduct(cart, product, false);

        addition.Should().Throw<DomainException>();
    }

    [Fact]
    public void Product_the_buyer_already_purchased_cannot_be_added_to_the_cart()
    {
        var cart = new Cart(WellKnownUsers.Explorer);
        var product = new Product(Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, OfferedOn);

        var addition = () => _cartFiller.AddProduct(cart, product, true);

        addition.Should().Throw<DomainException>();
        cart.Items.Should().BeEmpty();
    }
}
