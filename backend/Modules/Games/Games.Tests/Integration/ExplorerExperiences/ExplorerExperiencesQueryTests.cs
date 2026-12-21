using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.ExplorerExperiences;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.ExplorerExperiences;

public class ExplorerExperiencesQueryTests : BaseIntegrationTest
{
    public ExplorerExperiencesQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_with_a_recorded_total_xp_gets_their_total_xp_level_title_and_next_threshold()
    {
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerWithRecordedTotalXp, "explorer");

        var level = await client.GetFromJsonAsync<ExplorerLevelDto>("/api/games/explorer-experiences/mine", JsonOptions);

        level.Should().Be(new ExplorerLevelDto(
            ExplorerExperienceSeed.ExperienceOfExplorerWithRecordedTotalXp.TotalXp, 2, "Wanderer", 100, 250));
    }

    [Fact]
    public async Task Explorer_without_a_recorded_total_xp_gets_the_level_of_the_sum_of_the_xp_earned_on_challenges()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var level = await client.GetFromJsonAsync<ExplorerLevelDto>("/api/games/explorer-experiences/mine", JsonOptions);

        var earnedXp = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == WellKnownUsers.Explorer)
            .Sum(progress => progress.EarnedXp);
        level.Should().Be(new ExplorerLevelDto(earnedXp, 3, "Pathfinder", 250, 450));
    }

    [Fact]
    public async Task Explorer_without_progress_on_any_challenge_is_at_level_one_with_no_xp()
    {
        var client = Factory.CreateClientFor(Guid.NewGuid(), "explorer");

        var level = await client.GetFromJsonAsync<ExplorerLevelDto>("/api/games/explorer-experiences/mine", JsonOptions);

        level.Should().Be(new ExplorerLevelDto(0, 1, "Newcomer", 0, 100));
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_a_level()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/games/explorer-experiences/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_a_level()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/games/explorer-experiences/mine");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
