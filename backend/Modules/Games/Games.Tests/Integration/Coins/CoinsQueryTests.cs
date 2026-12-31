using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Coins;
using Games.Domain.CoinAccounts;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.Coins;

public class CoinsQueryTests : BaseIntegrationTest
{
    public CoinsQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_with_an_account_gets_the_sum_of_its_changes_as_the_balance()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");

        var balance = await client.GetFromJsonAsync<CoinBalanceDto>("/api/games/coins/balance", JsonOptions);

        balance.Should().Be(new CoinBalanceDto(
            CoinAccountSeed.AccountOfExplorerWithRecordedTotalXp.Changes.Sum(change => change.Amount)));
    }

    [Fact]
    public async Task Explorer_who_spent_coins_gets_the_balance_of_the_account_and_not_their_total_xp()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLastEpisodeOfPainter, "explorer");

        var balance = await client.GetFromJsonAsync<CoinBalanceDto>("/api/games/coins/balance", JsonOptions);

        // They started with 120 coins, as much as their total XP, and paid 15 and 25 for two episodes.
        balance.Should().Be(new CoinBalanceDto(80));
    }

    [Fact]
    public async Task Explorer_with_a_recorded_total_xp_but_no_account_gets_that_xp_as_the_balance_and_no_account_is_stored()
    {
        var explorerId = ExplorerExperienceSeed.ExplorerAtLevelTen;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var balance = await client.GetFromJsonAsync<CoinBalanceDto>("/api/games/coins/balance", JsonOptions);

        balance.Should().Be(new CoinBalanceDto(ExplorerExperienceSeed.ExperienceOfExplorerAtLevelTen.TotalXp));
        HasAccount(explorerId).Should().BeFalse();
    }

    [Fact]
    public async Task Explorer_with_xp_only_from_before_levels_gets_the_sum_of_the_xp_earned_on_challenges_as_the_balance()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var balance = await client.GetFromJsonAsync<CoinBalanceDto>("/api/games/coins/balance", JsonOptions);

        balance.Should().Be(new CoinBalanceDto(ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer)
            .Sum(progress => progress.EarnedXp)));
    }

    [Fact]
    public async Task Explorer_with_earlier_xp_but_no_account_gets_one_starting_change_without_a_time_and_no_account_is_stored()
    {
        var explorerId = WellKnownUsers.Explorer;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<CoinChangeDto>>("/api/games/coins/history", JsonOptions);

        var earnedXp = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == explorerId)
            .Sum(progress => progress.EarnedXp);
        history!.Items.Should().Equal(new CoinChangeDto(earnedXp, CoinReasonKind.StartingBalance, null, null));
        history.TotalCount.Should().Be(history.Items.Count);
        HasAccount(explorerId).Should().BeFalse();
    }

    [Fact]
    public async Task History_holds_only_the_explorers_own_changes_from_the_newest_with_the_starting_balance_last()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");

        var history = await client.GetFromJsonAsync<PageResult<CoinChangeDto>>("/api/games/coins/history", JsonOptions);

        // The seed records the changes oldest first, starting with the starting balance.
        var expected = CoinAccountSeed.AccountOfExplorerWithRecordedTotalXp.Changes
            .Reverse()
            .Select(change => new CoinChangeDto(change.Amount, change.Reason.Kind, change.Reason.Name, change.OccurredAt))
            .ToList();
        history!.Items.Should().Equal(expected);
        history.TotalCount.Should().Be(expected.Count);
    }

    [Theory]
    [InlineData("balance")]
    [InlineData("history")]
    public async Task Anonymous_user_cannot_see_coins(string resource)
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync($"/api/games/coins/{resource}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("balance")]
    [InlineData("history")]
    public async Task Administrator_cannot_see_coins(string resource)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync($"/api/games/coins/{resource}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private bool HasAccount(Guid touristId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.CoinAccounts.Any(account => account.TouristId == touristId);
    }
}
