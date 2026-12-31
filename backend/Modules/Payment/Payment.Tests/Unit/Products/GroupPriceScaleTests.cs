using FluentAssertions;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Products;

public class GroupPriceScaleTests
{
    [Theory]
    [InlineData(3, 10, 3, 20)]
    [InlineData(3, 20, 5, 10)]
    public void Scale_with_a_repeated_group_size_or_a_lower_percentage_for_a_larger_group_cannot_be_created(
        int firstMinParticipants,
        int firstPercentage,
        int secondMinParticipants,
        int secondPercentage)
    {
        var creation = () => new GroupPriceScale(
            [new(firstMinParticipants, firstPercentage), new(secondMinParticipants, secondPercentage)]);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Larger_group_can_have_the_same_percentage_as_a_smaller_one()
    {
        var scale = new GroupPriceScale([new(3, 10), new(5, 10)]);

        scale.Tiers.Should().Equal(new GroupPriceTier(3, 10), new GroupPriceTier(5, 10));
    }

    [Fact]
    public void Scale_without_tiers_cannot_be_created()
    {
        var creation = () => new GroupPriceScale([]);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tiers_entered_in_any_order_are_ordered_by_the_number_of_participants()
    {
        var scale = new GroupPriceScale([new(10, 30), new(3, 10), new(5, 20)]);

        scale.Tiers.Should().Equal(new GroupPriceTier(3, 10), new GroupPriceTier(5, 20), new GroupPriceTier(10, 30));
    }

    [Fact]
    public void Group_smaller_than_the_smallest_tier_pays_the_current_price()
    {
        var scale = new GroupPriceScale([new(3, 10), new(5, 20)]);

        var price = scale.PricePerPersonFor(100, 95, 2);

        price.Should().Be(95);
    }

    [Theory]
    [InlineData(3, 90)]
    [InlineData(4, 90)]
    [InlineData(5, 80)]
    public void Group_pays_the_price_of_the_largest_tier_it_reaches(int groupSize, int expectedPrice)
    {
        var scale = new GroupPriceScale([new(3, 10), new(5, 20)]);

        var price = scale.PricePerPersonFor(100, 100, groupSize);

        price.Should().Be(expectedPrice);
    }

    [Fact]
    public void Price_per_person_is_rounded_up_to_the_next_whole_ec()
    {
        var scale = new GroupPriceScale([new(3, 15)]);

        var price = scale.PricePerPersonFor(99, 99, 3);

        price.Should().Be(85);
    }

    [Theory]
    [InlineData(70, 70)]
    [InlineData(90, 80)]
    public void Group_pays_the_better_of_the_discounted_price_and_the_tier_price(int discountedPrice, int expectedPrice)
    {
        var scale = new GroupPriceScale([new(3, 20)]);

        var price = scale.PricePerPersonFor(100, discountedPrice, 3);

        price.Should().Be(expectedPrice);
    }
}
