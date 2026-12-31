using FluentAssertions;
using Games.Domain.CoinAccounts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Integration.Coins;

// Two requests that load the same data at the same moment cannot be arranged reliably through HTTP, so
// these tests, unlike the others, load and save through two contexts.
public class ConcurrentAwardTests : BaseIntegrationTest
{
    private const int FirstAward = 10;
    private const int SecondAward = 30;

    private static readonly Guid Explorer = ExplorerExperienceSeed.ExplorerWithRecordedTotalXp;
    private static readonly DateTime Moment = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    public ConcurrentAwardTests(GamesApiFactory factory) : base(factory) { }

    // The first request changes only the account, so only the version of the account can stop the second.
    [Fact]
    public async Task Second_save_of_the_same_coin_account_is_rejected_and_stores_neither_coins_nor_xp()
    {
        using var firstContext = Factory.CreateContext<GamesDbContext>();
        using var secondContext = Factory.CreateContext<GamesDbContext>();
        var firstAccount = await firstContext.CoinAccounts.SingleAsync(account => account.TouristId == Explorer);
        var secondAccount = await secondContext.CoinAccounts.SingleAsync(account => account.TouristId == Explorer);
        var secondExperience = await secondContext.ExplorerExperiences.SingleAsync(experience => experience.TouristId == Explorer);
        var balanceBefore = firstAccount.Balance();
        var xpBefore = secondExperience.TotalXp;
        firstAccount.Earn(new(FirstAward, xpBefore, xpBefore + FirstAward), new CoinReason(CoinReasonKind.Plan, null), Moment);
        secondAccount.Earn(secondExperience.Award(SecondAward), new CoinReason(CoinReasonKind.Plan, null), Moment);
        await firstContext.SaveChangesAsync();

        var secondSave = () => secondContext.SaveChangesAsync();

        await secondSave.Should().ThrowAsync<DomainException>();
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.CoinAccounts.Single(account => account.TouristId == Explorer).Balance()
            .Should().Be(balanceBefore + FirstAward);
        assertContext.ExplorerExperiences.Single(experience => experience.TouristId == Explorer).TotalXp
            .Should().Be(xpBefore);
    }

    // The first request changes only the total XP, so only that total can stop the second.
    [Fact]
    public async Task Second_save_of_the_same_total_xp_is_rejected_and_stores_neither_coins_nor_xp()
    {
        using var firstContext = Factory.CreateContext<GamesDbContext>();
        using var secondContext = Factory.CreateContext<GamesDbContext>();
        var firstExperience = await firstContext.ExplorerExperiences.SingleAsync(experience => experience.TouristId == Explorer);
        var secondExperience = await secondContext.ExplorerExperiences.SingleAsync(experience => experience.TouristId == Explorer);
        var secondAccount = await secondContext.CoinAccounts.SingleAsync(account => account.TouristId == Explorer);
        var balanceBefore = secondAccount.Balance();
        var xpBefore = firstExperience.TotalXp;
        firstExperience.Award(FirstAward);
        secondAccount.Earn(secondExperience.Award(SecondAward), new CoinReason(CoinReasonKind.Plan, null), Moment);
        await firstContext.SaveChangesAsync();

        var secondSave = () => secondContext.SaveChangesAsync();

        await secondSave.Should().ThrowAsync<DomainException>();
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.ExplorerExperiences.Single(experience => experience.TouristId == Explorer).TotalXp
            .Should().Be(xpBefore + FirstAward);
        assertContext.CoinAccounts.Single(account => account.TouristId == Explorer).Balance().Should().Be(balanceBefore);
    }

    // As when an explorer unlocks episodes of two stories at the same moment with coins for only one.
    [Fact]
    public async Task Second_spending_from_the_same_coin_account_is_rejected_and_spends_nothing()
    {
        using var firstContext = Factory.CreateContext<GamesDbContext>();
        using var secondContext = Factory.CreateContext<GamesDbContext>();
        var firstAccount = await firstContext.CoinAccounts.SingleAsync(account => account.TouristId == Explorer);
        var secondAccount = await secondContext.CoinAccounts.SingleAsync(account => account.TouristId == Explorer);
        var balance = firstAccount.Balance();
        firstAccount.Spend(balance, new CoinReason(CoinReasonKind.UnlockedEpisode, "Slikar bez potpisa: Skica"), Moment);
        secondAccount.Spend(balance, new CoinReason(CoinReasonKind.UnlockedEpisode, "Tajna časovničara: Radionica"), Moment);
        await firstContext.SaveChangesAsync();

        var secondSave = () => secondContext.SaveChangesAsync();

        await secondSave.Should().ThrowAsync<DomainException>();
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.CoinAccounts.Single(account => account.TouristId == Explorer).Balance().Should().Be(0);
    }

    // Neither request finds an account, so both add one, as for a member of a hunt without earlier XP.
    [Fact]
    public async Task Second_first_account_of_the_same_explorer_is_rejected()
    {
        var newcomer = GroupHuntRunSeed.MemberWithoutExperience;
        using var firstContext = Factory.CreateContext<GamesDbContext>();
        using var secondContext = Factory.CreateContext<GamesDbContext>();
        firstContext.CoinAccounts.Add(new CoinAccount(newcomer, FirstAward));
        secondContext.CoinAccounts.Add(new CoinAccount(newcomer, SecondAward));
        await firstContext.SaveChangesAsync();

        var secondSave = () => secondContext.SaveChangesAsync();

        await secondSave.Should().ThrowAsync<DomainException>();
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.CoinAccounts.Single(account => account.TouristId == newcomer).Balance().Should().Be(FirstAward);
    }
}
