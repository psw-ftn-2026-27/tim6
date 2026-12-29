using FluentAssertions;
using Payment.Domain.GroupPurchases;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.GroupPurchases;

public class GroupPurchaseOpenerTests
{
    private static readonly DateTime OpenedAt = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly GroupPurchaseOpener _opener = new();

    [Fact]
    public void Group_purchase_of_a_tour_that_is_not_in_the_offer_cannot_be_opened()
    {
        var product = CreateProduct();
        product.WithdrawFromOffer();

        var open = () => _opener.Open(
            WellKnownUsers.Explorer, product, OpenedAt.AddDays(7), new Share(100, null), isAlreadyPurchased: false, OpenedAt);

        open.Should().Throw<DomainException>();
    }

    [Fact]
    public void Organizer_who_already_owns_the_tour_cannot_open_a_group_purchase()
    {
        var product = CreateProduct();

        var open = () => _opener.Open(
            WellKnownUsers.Explorer, product, OpenedAt.AddDays(7), new Share(100, null), isAlreadyPurchased: true, OpenedAt);

        open.Should().Throw<DomainException>();
    }

    private static Product CreateProduct()
    {
        return new Product(
            Guid.NewGuid(), "Vinogradi Sremskih Karlovaca", WellKnownUsers.SecondExplorer, 300, new DateOnly(2026, 10, 1));
    }
}
