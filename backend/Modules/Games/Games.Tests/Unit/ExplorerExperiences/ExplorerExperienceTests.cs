using FluentAssertions;
using Games.Domain.ExplorerExperiences;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.ExplorerExperiences;

public class ExplorerExperienceTests
{
    [Fact]
    public void Award_raises_the_total_xp_by_the_exact_amount_and_records_the_total_before_and_after_it()
    {
        var experience = new ExplorerExperience(Guid.NewGuid(), 120);

        var award = experience.Award(30);

        experience.TotalXp.Should().Be(150);
        award.Should().Be(new XpAward(30, 120, 150));
    }

    [Fact]
    public void Award_marked_to_bring_no_coins_has_its_xp_and_zero_coins()
    {
        var experience = new ExplorerExperience(Guid.NewGuid(), 120);

        var award = experience.AwardWithoutCoins(30);

        experience.TotalXp.Should().Be(150);
        award.Amount.Should().Be(30);
        award.Coins.Should().Be(0);
    }

    [Fact]
    public void Total_xp_cannot_start_from_a_negative_amount()
    {
        var creation = () => new ExplorerExperience(Guid.NewGuid(), -1);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Negative_award_is_rejected_and_the_total_xp_stays_the_same()
    {
        var experience = new ExplorerExperience(Guid.NewGuid(), 120);

        var awarding = () => experience.Award(-1);

        awarding.Should().Throw<DomainException>();
        experience.TotalXp.Should().Be(120);
    }
}
