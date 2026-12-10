using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountPeriodTests
{
    private static readonly DateOnly Start = new(2026, 12, 1);

    [Fact]
    public void Period_that_ends_before_it_starts_does_not_exist()
    {
        var creation = () => new DiscountPeriod(Start, Start.AddDays(-1));

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Period_of_fourteen_days_counting_both_days_is_allowed()
    {
        var period = new DiscountPeriod(Start, Start.AddDays(13));

        period.End.Should().Be(Start.AddDays(13));
    }

    [Fact]
    public void Period_of_fifteen_days_counting_both_days_does_not_exist()
    {
        var creation = () => new DiscountPeriod(Start, Start.AddDays(14));

        creation.Should().Throw<DomainException>();
    }
}
