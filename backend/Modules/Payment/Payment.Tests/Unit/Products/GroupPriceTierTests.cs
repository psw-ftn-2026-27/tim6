using FluentAssertions;
using Payment.Domain.Products;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Products;

public class GroupPriceTierTests
{
    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 0)]
    [InlineData(2, 100)]
    public void Tier_for_fewer_than_two_participants_or_with_a_percentage_outside_one_to_ninety_nine_cannot_be_created(
        int minParticipants,
        int percentage)
    {
        var creation = () => new GroupPriceTier(minParticipants, percentage);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(1)]
    [InlineData(99)]
    public void Tier_for_two_participants_with_the_lowest_or_highest_percentage_is_allowed(int percentage)
    {
        var tier = new GroupPriceTier(2, percentage);

        tier.MinParticipants.Should().Be(2);
        tier.Percentage.Should().Be(percentage);
    }
}
