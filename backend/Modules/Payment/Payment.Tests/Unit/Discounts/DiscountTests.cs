using FluentAssertions;
using Payment.Domain.Discounts;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.Discounts;

public class DiscountTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    [Fact]
    public void Discount_without_any_product_cannot_be_created()
    {
        var creation = () => new Discount(
            WellKnownUsers.Explorer,
            [],
            20,
            new DiscountPeriod(Today, Today.AddDays(3)),
            Today);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Discount_with_a_percentage_outside_one_to_one_hundred_cannot_be_created(int percentage)
    {
        var creation = () => new Discount(
            WellKnownUsers.Explorer,
            [Guid.NewGuid()],
            percentage,
            new DiscountPeriod(Today, Today.AddDays(3)),
            Today);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_starting_before_today_cannot_be_created()
    {
        var creation = () => new Discount(
            WellKnownUsers.Explorer,
            [Guid.NewGuid()],
            20,
            new DiscountPeriod(Today.AddDays(-1), Today.AddDays(3)),
            Today);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_starting_today_can_be_created()
    {
        var discount = new Discount(
            WellKnownUsers.Explorer,
            [Guid.NewGuid()],
            20,
            new DiscountPeriod(Today, Today.AddDays(3)),
            Today);

        discount.Period.Start.Should().Be(Today);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(7)]
    public void Started_discount_cannot_be_changed(int daysLater)
    {
        var discount = CreateDiscountStartingInTwoDays();

        var change = () => discount.Change(
            [Guid.NewGuid()],
            30,
            new DiscountPeriod(Today.AddDays(10), Today.AddDays(12)),
            Today.AddDays(daysLater));

        change.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(3)]
    [InlineData(7)]
    public void Started_discount_cannot_be_deleted(int daysLater)
    {
        var discount = CreateDiscountStartingInTwoDays();

        var deletion = () => discount.EnsureCanBeDeleted(Today.AddDays(daysLater));

        deletion.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Change_of_a_scheduled_discount_rejects_a_percentage_outside_the_range(int percentage)
    {
        var discount = CreateDiscountStartingInTwoDays();

        var change = () => discount.Change(
            discount.ProductIds.ToList(),
            percentage,
            discount.Period,
            Today);

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Scheduled_discount_cannot_be_ended_early()
    {
        var discount = CreateDiscountStartingInTwoDays();

        var ending = () => discount.EndEarly(Today);

        ending.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_ended_early_is_ended_the_same_day_and_ends_on_that_day()
    {
        var discount = CreateDiscountStartingInTwoDays();

        discount.EndEarly(Today.AddDays(3));

        discount.StatusOn(Today.AddDays(3)).Should().Be(DiscountStatus.Ended);
        discount.Period.End.Should().Be(Today.AddDays(3));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(5)]
    public void Scheduled_or_active_discount_has_no_report(int daysLater)
    {
        var discount = CreateDiscountStartingInTwoDays();

        var reporting = () => discount.EnsureCanBeReported(Today.AddDays(daysLater));

        reporting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Discount_that_ended_as_planned_has_a_report()
    {
        var discount = CreateDiscountStartingInTwoDays();

        var reporting = () => discount.EnsureCanBeReported(Today.AddDays(6));

        reporting.Should().NotThrow();
    }

    [Fact]
    public void Discount_ended_early_has_a_report()
    {
        var discount = CreateDiscountStartingInTwoDays();
        discount.EndEarly(Today.AddDays(3));

        var reporting = () => discount.EnsureCanBeReported(Today.AddDays(3));

        reporting.Should().NotThrow();
    }

    [Fact]
    public void Discounted_price_is_the_regular_price_reduced_by_the_percentage_and_rounded_down()
    {
        var discount = new Discount(
            WellKnownUsers.Explorer,
            [Guid.NewGuid()],
            30,
            new DiscountPeriod(Today, Today.AddDays(3)),
            Today);

        var price = discount.PriceFor(discount.ProductIds.Single(), 199);

        price.Should().Be(139);
    }

    [Fact]
    public void Scheduled_discount_with_one_percentage_changed_to_tiers_has_only_tiers()
    {
        var discount = CreateDiscountStartingInTwoDays();
        var tiers = new DiscountTiers([new(3, 30)], 10);

        discount.Change(discount.ProductIds.ToList(), tiers, discount.Period, Today);

        discount.Tiers.Should().Be(tiers);
        discount.Percentage.Should().BeNull();
    }

    [Fact]
    public void Scheduled_tiered_discount_changed_to_one_percentage_has_only_the_percentage()
    {
        var discount = CreateTieredDiscountStartingInTwoDays();

        discount.Change(discount.ProductIds.ToList(), 25, discount.Period, Today);

        discount.Percentage.Should().Be(25);
        discount.Tiers.Should().BeNull();
    }

    [Theory]
    [InlineData(2)]
    [InlineData(6)]
    public void Started_discount_cannot_get_new_tiers(int daysLater)
    {
        var discount = CreateTieredDiscountStartingInTwoDays();

        var change = () => discount.Change(
            discount.ProductIds.ToList(),
            new DiscountTiers([new(5, 40)], 0),
            new DiscountPeriod(Today.AddDays(10), Today.AddDays(12)),
            Today.AddDays(daysLater));

        change.Should().Throw<DomainException>();
    }

    [Fact]
    public void Taken_seats_of_one_product_do_not_change_the_price_of_another_product_on_the_same_discount()
    {
        var popularProduct = Guid.NewGuid();
        var otherProduct = Guid.NewGuid();
        var discount = CreateActiveTieredDiscountOn(popularProduct, otherProduct);

        discount.TakeSeat(popularProduct);

        discount.PriceFor(popularProduct, 200).Should().Be(160);
        discount.PriceFor(otherProduct, 200).Should().Be(140);
    }

    [Fact]
    public void Buyer_after_the_last_seat_of_a_tier_takes_a_seat_in_the_next_tier()
    {
        var product = Guid.NewGuid();
        var discount = CreateActiveTieredDiscountOn(product);
        discount.TakeSeat(product);

        discount.TakeSeat(product);

        discount.TakenSeats.Select(seat => seat.Number).Should().Equal(1, 2);
    }

    [Fact]
    public void Buyer_after_all_tiers_are_full_takes_no_seat()
    {
        var product = Guid.NewGuid();
        var discount = CreateActiveTieredDiscountOn(product);
        discount.TakeSeat(product);
        discount.TakeSeat(product);

        discount.TakeSeat(product);

        discount.TakenSeats.Should().HaveCount(2);
    }

    private static Discount CreateDiscountStartingInTwoDays()
    {
        return new Discount(
            WellKnownUsers.Explorer,
            [Guid.NewGuid()],
            20,
            new DiscountPeriod(Today.AddDays(2), Today.AddDays(5)),
            Today);
    }

    private static Discount CreateActiveTieredDiscountOn(params Guid[] productIds)
    {
        return new Discount(
            WellKnownUsers.Explorer,
            productIds,
            new DiscountTiers([new(1, 30), new(1, 20)], 10),
            new DiscountPeriod(Today, Today.AddDays(3)),
            Today);
    }

    private static Discount CreateTieredDiscountStartingInTwoDays()
    {
        return new Discount(
            WellKnownUsers.Explorer,
            [Guid.NewGuid()],
            new DiscountTiers([new(3, 30), new(5, 20)], 10),
            new DiscountPeriod(Today.AddDays(2), Today.AddDays(5)),
            Today);
    }
}
