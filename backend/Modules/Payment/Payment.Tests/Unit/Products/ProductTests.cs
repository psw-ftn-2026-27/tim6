using FluentAssertions;
using Payment.Domain.Discounts;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Products;

public class ProductTests
{
    private static readonly DateOnly OfferedOn = new(2026, 10, 1);

    [Fact]
    public void Product_that_entered_the_offer_after_the_period_started_was_not_in_the_offer_throughout_it()
    {
        var period = new DiscountPeriod(OfferedOn.AddDays(-1), OfferedOn.AddDays(4));
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);

        var wasInOffer = product.WasInOfferThroughout(period);

        wasInOffer.Should().BeFalse();
    }

    [Fact]
    public void Product_that_entered_the_offer_on_the_first_day_of_the_period_was_in_the_offer_throughout_it()
    {
        var period = new DiscountPeriod(OfferedOn, OfferedOn.AddDays(4));
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);

        var wasInOffer = product.WasInOfferThroughout(period);

        wasInOffer.Should().BeTrue();
    }

    [Fact]
    public void Product_without_a_first_day_in_the_offer_was_in_the_offer_throughout_any_period()
    {
        var period = new DiscountPeriod(OfferedOn, OfferedOn.AddDays(4));
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100);

        var wasInOffer = product.WasInOfferThroughout(period);

        wasInOffer.Should().BeTrue();
    }

    [Fact]
    public void Withdrawing_a_product_from_the_offer_keeps_its_first_day_in_the_offer()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);

        product.WithdrawFromOffer();

        product.FirstOfferedOn.Should().Be(OfferedOn);
    }

    [Fact]
    public void Returning_a_product_to_the_offer_keeps_its_first_day_in_the_offer()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);
        product.WithdrawFromOffer();

        product.ReturnToOffer();

        product.FirstOfferedOn.Should().Be(OfferedOn);
    }

    [Fact]
    public void Putting_a_product_in_the_offer_again_keeps_its_first_day_in_the_offer()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);
        product.WithdrawFromOffer();

        product.PutInOfferAgain("Šetnja Petrovaradinom", 250);

        product.FirstOfferedOn.Should().Be(OfferedOn);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Product_with_a_price_less_than_zero_cannot_be_created(int price)
    {
        var creation = () => new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, price, OfferedOn);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Product_with_a_price_of_zero_is_created_in_the_offer()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 0, OfferedOn);

        product.IsInOffer.Should().BeTrue();
        product.Price.Should().Be(0);
    }

    [Fact]
    public void Product_put_in_offer_again_takes_the_new_name_and_price_and_is_in_offer()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);
        product.WithdrawFromOffer();

        product.PutInOfferAgain("Šetnja Petrovaradinom", 250);

        product.Name.Should().Be("Šetnja Petrovaradinom");
        product.Price.Should().Be(250);
        product.IsInOffer.Should().BeTrue();
    }

    [Fact]
    public void Product_cannot_be_put_in_offer_again_with_a_price_less_than_zero()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);

        var putting = () => product.PutInOfferAgain("Šetnja tvrđavom", -1);

        putting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Group_price_scale_cannot_be_set_by_someone_who_does_not_own_the_product()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);

        var setting = () => product.SetGroupPriceScale(WellKnownUsers.SecondExplorer, new GroupPriceScale([new(3, 10)]));

        setting.Should().Throw<DomainException>();
        product.GroupPriceScale.Should().BeNull();
    }

    [Fact]
    public void Group_price_scale_cannot_be_removed_by_someone_who_does_not_own_the_product()
    {
        var product = new Product(Guid.NewGuid(), "Šetnja tvrđavom", WellKnownUsers.Explorer, 100, OfferedOn);
        var scale = new GroupPriceScale([new(3, 10)]);
        product.SetGroupPriceScale(WellKnownUsers.Explorer, scale);

        var removal = () => product.RemoveGroupPriceScale(WellKnownUsers.SecondExplorer);

        removal.Should().Throw<DomainException>();
        product.GroupPriceScale.Should().Be(scale);
    }
}
