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

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(5, 6)]
    public void Period_length_counts_started_days_including_the_first_and_the_last_day(int daysAfterStart, int expectedLength)
    {
        var period = new DiscountPeriod(Start, Start.AddDays(daysAfterStart));

        var length = period.LengthInDays;

        length.Should().Be(expectedLength);
    }

    [Fact]
    public void Preceding_period_has_the_same_length_and_ends_the_day_before_the_start()
    {
        var period = new DiscountPeriod(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 15));

        var preceding = period.Preceding();

        preceding.Start.Should().Be(new DateOnly(2026, 12, 4));
        preceding.End.Should().Be(new DateOnly(2026, 12, 9));
    }
}
