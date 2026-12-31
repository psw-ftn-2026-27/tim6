using FluentAssertions;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.CoinAccounts;

public class CoinAccountTests
{
    private static readonly DateTime Moment = new(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Account_of_a_tourist_with_earlier_xp_starts_with_as_many_coins_in_one_change_without_a_time()
    {
        var account = new CoinAccount(Guid.NewGuid(), 120);

        account.Balance().Should().Be(120);
        var change = account.Changes.Should().ContainSingle().Subject;
        change.Amount.Should().Be(120);
        change.Reason.Should().Be(new CoinReason(CoinReasonKind.StartingBalance, null));
        change.OccurredAt.Should().BeNull();
    }

    [Fact]
    public void Account_of_a_tourist_without_earlier_xp_starts_empty()
    {
        var account = new CoinAccount(Guid.NewGuid(), 0);

        account.Balance().Should().Be(0);
        account.Changes.Should().BeEmpty();
    }

    [Fact]
    public void Account_cannot_start_from_a_negative_amount()
    {
        var creation = () => new CoinAccount(Guid.NewGuid(), -1);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Earning_raises_the_balance_by_the_coins_of_the_award_and_records_one_change_with_its_reason_and_time()
    {
        var account = new CoinAccount(Guid.NewGuid(), 120);
        var reason = new CoinReason(CoinReasonKind.Challenge, "Kapije tvrđave");

        account.Earn(new XpAward(30, 120, 150), reason, Moment);

        account.Balance().Should().Be(150);
        account.Changes.Should().HaveCount(2);
        var change = account.Changes[1];
        change.Amount.Should().Be(30);
        change.Reason.Should().Be(reason);
        change.OccurredAt.Should().Be(Moment);
    }

    [Fact]
    public void Award_without_coins_leaves_no_change()
    {
        var account = new CoinAccount(Guid.NewGuid(), 0);

        account.Earn(new XpAward(0, 120, 120), new CoinReason(CoinReasonKind.Challenge, "Kapije tvrđave"), Moment);

        account.Changes.Should().BeEmpty();
    }

    [Fact]
    public void Spending_lowers_the_balance_and_records_one_negative_change_with_its_reason_and_time()
    {
        var account = new CoinAccount(Guid.NewGuid(), 120);
        var reason = new CoinReason(CoinReasonKind.UnlockedEpisode, "Tajna časovničara: Radionica");

        account.Spend(20, reason, Moment);

        account.Balance().Should().Be(100);
        account.Changes.Should().HaveCount(2);
        var change = account.Changes[1];
        change.Amount.Should().Be(-20);
        change.Reason.Should().Be(reason);
        change.OccurredAt.Should().Be(Moment);
    }

    [Theory]
    [InlineData(121)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Spending_more_than_the_balance_or_no_positive_amount_is_rejected_and_leaves_no_change(int amount)
    {
        var account = new CoinAccount(Guid.NewGuid(), 120);

        var spending = () => account.Spend(amount, new CoinReason(CoinReasonKind.UnlockedEpisode, "Tajna časovničara: Radionica"), Moment);

        spending.Should().Throw<DomainException>();
        account.Changes.Should().ContainSingle();
    }
}
