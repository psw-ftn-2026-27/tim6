using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.SpotSuggesting;
using Games.Tests.Integration.Seeds;
using Xunit;

namespace Games.Tests.Integration.SpotSuggesting;

public class SpotSuggestingQueryTests : BaseIntegrationTest
{
    public SpotSuggestingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sees_only_their_own_suggestions()
    {
        var explorerId = ExplorerExperienceSeed.ExplorerAtLevelTen;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var mine = await client.GetFromJsonAsync<MySpotSuggestionsDto>("/api/games/spot-suggestions/mine", JsonOptions);

        var expectedIds = SpotSuggestionSeed.All
            .Where(suggestion => suggestion.AuthorId == explorerId)
            .Select(suggestion => suggestion.Id);
        mine!.Suggestions.Select(suggestion => suggestion.Id).Should().BeEquivalentTo(expectedIds);
    }
}
