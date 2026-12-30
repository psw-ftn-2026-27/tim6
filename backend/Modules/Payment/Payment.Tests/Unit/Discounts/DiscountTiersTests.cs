using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountTiersTests
{
    [Fact]
    public void Tiers_without_any_tier_with_a_number_of_buyers_cannot_be_created()
    {
        var creation = () => new DiscountTiers([], 5);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void More_than_three_tiers_with_a_number_of_buyers_cannot_be_created()
    {
        var creation = () => new DiscountTiers([new(1, 40), new(1, 30), new(1, 20), new(1, 10)], 5);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Three_tiers_with_no_discount_for_the_remaining_purchases_are_allowed()
    {
        var tiers = new DiscountTiers([new(3, 30), new(3, 20), new(3, 10)], 0);

        tiers.Items.Should().Equal(new DiscountTier(3, 30), new DiscountTier(3, 20), new DiscountTier(3, 10));
        tiers.RemainingPercentage.Should().Be(0);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Percentage_for_the_remaining_purchases_outside_zero_to_one_hundred_is_rejected(int remainingPercentage)
    {
        var creation = () => new DiscountTiers([new(3, 100)], remainingPercentage);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(20, 20, 5)]
    [InlineData(20, 30, 5)]
    [InlineData(30, 20, 20)]
    [InlineData(30, 20, 25)]
    public void Percentage_that_is_not_lower_than_the_previous_one_is_rejected(
        int firstPercentage,
        int secondPercentage,
        int remainingPercentage)
    {
        var creation = () => new DiscountTiers(
            [new(3, firstPercentage), new(3, secondPercentage)],
            remainingPercentage);

        creation.Should().Throw<DomainException>();
    }
}
