using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountTierTests
{
    [Fact]
    public void Tier_for_less_than_one_buyer_cannot_be_created()
    {
        var creation = () => new DiscountTier(0, 20);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Tier_with_a_percentage_outside_one_to_one_hundred_cannot_be_created(int percentage)
    {
        var creation = () => new DiscountTier(3, percentage);

        creation.Should().Throw<DomainException>();
    }
}
