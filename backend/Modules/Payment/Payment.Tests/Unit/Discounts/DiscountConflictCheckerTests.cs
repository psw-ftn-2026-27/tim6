using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountConflictCheckerTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    private readonly DiscountConflictChecker _checker = new();

    [Fact]
    public void Discount_cannot_include_another_owners_product()
    {
        var ownedProduct = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 200, Today);
        var anotherOwnersProduct = new Product(Guid.NewGuid(), "Bački salaši", WellKnownUsers.SecondExplorer, 150, Today);
        var discount = CreateDiscount([ownedProduct.Id, anotherOwnersProduct.Id], Today, Today.AddDays(3));

        var check = () => _checker.EnsureProductsAreOwnedAndInOffer(discount, [ownedProduct, anotherOwnersProduct]);

        check.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_cannot_include_a_product_withdrawn_from_the_offer()
    {
        var withdrawnProduct = new Product(Guid.NewGuid(), "Bački salaši", WellKnownUsers.Explorer, 150, Today);
        withdrawnProduct.WithdrawFromOffer();
        var discount = CreateDiscount([withdrawnProduct.Id], Today, Today.AddDays(3));

        var check = () => _checker.EnsureProductsAreOwnedAndInOffer(discount, [withdrawnProduct]);

        check.Should().Throw<DomainException>();
    }

    [Fact]
    public void Product_cannot_be_in_two_discounts_with_overlapping_periods()
    {
        var productId = Guid.NewGuid();
        var existing = CreateDiscount([productId], Today, Today.AddDays(3));
        var discount = CreateDiscount([Guid.NewGuid(), productId], Today.AddDays(3), Today.AddDays(6));

        var check = () => _checker.EnsureNoOverlap(discount, [existing]);

        check.Should().Throw<DomainException>();
    }

    [Fact]
    public void Change_of_a_discount_does_not_compare_it_with_itself()
    {
        var discount = CreateDiscount([Guid.NewGuid()], Today.AddDays(2), Today.AddDays(5));
        discount.Change(discount.ProductIds.ToList(), 30, new DiscountPeriod(Today.AddDays(3), Today.AddDays(6)), Today);

        var check = () => _checker.EnsureNoOverlap(discount, [discount]);

        check.Should().NotThrow();
    }

    private static Discount CreateDiscount(List<Guid> productIds, DateOnly start, DateOnly end)
    {
        return new Discount(WellKnownUsers.Explorer, productIds, 20, new DiscountPeriod(start, end), Today);
    }
}
