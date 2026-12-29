using FluentAssertions;
using Payment.Domain.PurchaseTokens;
using Shared.Tests;
using Xunit;

namespace Payment.Tests.Unit.PurchaseTokens;

public class PurchaseTokenTests
{
    private static readonly DateTime PurchasedAt = new(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Savings_on_a_purchase_are_its_regular_price_less_the_amount_taken_from_the_wallet()
    {
        var token = CreateToken(WellKnownUsers.SecondExplorer, priceAfterCoupon: 72, regularPrice: 100);

        var savings = token.Savings(22);

        savings.Should().Be(78);
    }

    [Fact]
    public void Savings_on_a_purchase_without_a_recorded_regular_price_cover_only_the_coupon_and_the_gift_card()
    {
        var token = CreateToken(WellKnownUsers.SecondExplorer, priceAfterCoupon: 72, regularPrice: null);

        var savings = token.Savings(22);

        savings.Should().Be(58);
    }

    [Fact]
    public void Savings_on_a_purchase_without_a_recorded_price_after_the_coupon_cover_only_the_coupon()
    {
        var token = CreateToken(Guid.Empty, priceAfterCoupon: 0, regularPrice: null);

        var savings = token.Savings(22);

        savings.Should().Be(8);
    }

    private static PurchaseToken CreateToken(Guid ownerId, int priceAfterCoupon, int? regularPrice)
    {
        return new PurchaseToken(
            WellKnownUsers.Explorer,
            Guid.NewGuid(),
            "Vinogradi Sremskih Karlovaca",
            PurchasedAt,
            ownerId,
            priceAfterCoupon,
            couponDiscount: 8,
            regularPrice: regularPrice);
    }
}
