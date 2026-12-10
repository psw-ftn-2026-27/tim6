using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.SpotSuggesting;
using Games.Application.SpotSuggestions;
using Games.Domain.SpotSuggestions;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.SpotSuggesting;

public class SpotSuggestingCommandTests : BaseIntegrationTest
{
    public SpotSuggestingCommandTests(GamesApiFactory factory) : base(factory) { }

    // Far from every seeded suggestion.
    private static readonly LocationDto FreeSpot = new(45.2600, 19.8700);

    private static SuggestSpotDto SuggestionAt(LocationDto spot) => new(
        "Dvorište sa lozom",
        "Skriveno dvorište sa starom vinovom lozom.",
        SpotCategory.Courtyard,
        spot,
        ["/api/shared/images/dvoriste-1.jpg", "/api/shared/images/dvoriste-2.jpg"],
        [new ClueDto("Potraži kapiju sa gvozdenim cvetom.", null), new ClueDto(null, "/api/shared/images/dvoriste-trag.jpg")],
        spot);

    [Fact]
    public async Task Explorer_at_level_ten_suggests_a_spot_that_is_stored_as_pending_with_all_its_data()
    {
        var request = SuggestionAt(FreeSpot);
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLevelTen, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var countBefore = arrangeContext.SpotSuggestions.Count();

        var response = await client.PostAsJsonAsync("/api/games/spot-suggestions", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var suggestionId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Count().Should().Be(countBefore + 1);
        var stored = assertContext.SpotSuggestions.Single(suggestion => suggestion.Id == suggestionId);
        stored.AuthorId.Should().Be(ExplorerExperienceSeed.ExplorerAtLevelTen);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Category.Should().Be(request.Category);
        stored.Location.Latitude.Should().Be(FreeSpot.Latitude);
        stored.Location.Longitude.Should().Be(FreeSpot.Longitude);
        stored.Photos.Should().Equal(request.Photos);
        stored.Clues.Select(clue => new ClueDto(clue.Text, clue.Photo)).Should().Equal(request.Clues);
        stored.Status.Should().Be(SpotSuggestionStatus.Pending);
        stored.SubmittedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
        stored.RejectionReason.Should().BeNull();
    }

    [Fact]
    public async Task Spot_right_next_to_another_authors_approved_suggestion_is_not_stored()
    {
        var approved = SpotSuggestionSeed.SecondExplorersApprovedViewpoint;
        var request = SuggestionAt(new LocationDto(approved.Location.Latitude + 0.0001, approved.Location.Longitude));
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLevelTen, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var countBefore = arrangeContext.SpotSuggestions.Count();

        var response = await client.PostAsJsonAsync("/api/games/spot-suggestions", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Count().Should().Be(countBefore);
        assertContext.SpotSuggestions.Any(suggestion =>
            suggestion.Location.Latitude == request.Location.Latitude
            && suggestion.Location.Longitude == request.Location.Longitude).Should().BeFalse();
    }

    [Fact]
    public async Task Explorer_without_a_recorded_total_xp_whose_challenge_xp_reaches_level_ten_suggests_a_spot()
    {
        var explorerId = ChallengeProgressSeed.ExplorerAtLevelTenWithoutRecordedTotalXp;
        var client = Factory.CreateClientFor(explorerId, "explorer");

        var response = await client.PostAsJsonAsync("/api/games/spot-suggestions", SuggestionAt(FreeSpot), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var suggestionId = await response.Content.ReadFromJsonAsync<Guid>(JsonOptions);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Single(suggestion => suggestion.Id == suggestionId).AuthorId.Should().Be(explorerId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_suggest_a_spot()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/games/spot-suggestions", SuggestionAt(FreeSpot), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_suggest_a_spot()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync("/api/games/spot-suggestions", SuggestionAt(FreeSpot), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Author_edits_a_pending_suggestion_and_its_content_is_stored_while_its_location_stays()
    {
        var pending = SpotSuggestionSeed.LevelTenExplorersPendingCourtyard;
        var request = new EditSpotDto(
            "Dvorište sa bunarom",
            "Dvorište sa starim kamenim bunarom.",
            SpotCategory.HistoricSite,
            ["/api/shared/images/bunar-1.jpg", "/api/shared/images/bunar-2.jpg"],
            []);
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLevelTen, "explorer");

        var response = await client.PutAsJsonAsync($"/api/games/spot-suggestions/{pending.Id}", request, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.SpotSuggestions.Single(suggestion => suggestion.Id == pending.Id);
        stored.Name.Should().Be(request.Name);
        stored.Description.Should().Be(request.Description);
        stored.Category.Should().Be(request.Category);
        stored.Photos.Should().Equal(request.Photos);
        stored.Clues.Should().BeEmpty();
        stored.Location.Should().Be(pending.Location);
        stored.Status.Should().Be(SpotSuggestionStatus.Pending);
    }

    [Fact]
    public async Task Author_withdraws_a_pending_suggestion_and_it_is_deleted()
    {
        var pending = SpotSuggestionSeed.LevelTenExplorersPendingCourtyard;
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLevelTen, "explorer");

        var response = await client.DeleteAsync($"/api/games/spot-suggestions/{pending.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Any(suggestion => suggestion.Id == pending.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Withdrawing_another_explorers_suggestion_does_not_delete_it()
    {
        var othersPending = SpotSuggestionSeed.SecondExplorersPendingHistoricSite;
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLevelTen, "explorer");

        var response = await client.DeleteAsync($"/api/games/spot-suggestions/{othersPending.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Any(suggestion => suggestion.Id == othersPending.Id).Should().BeTrue();
    }

    [Fact]
    public async Task Withdrawing_a_suggestion_that_does_not_exist_deletes_nothing()
    {
        int countBefore;
        using (var arrangeContext = Factory.CreateContext<GamesDbContext>())
        {
            countBefore = arrangeContext.SpotSuggestions.Count();
        }
        var client = Factory.CreateClientFor(ExplorerExperienceSeed.ExplorerAtLevelTen, "explorer");

        var response = await client.DeleteAsync($"/api/games/spot-suggestions/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Count().Should().Be(countBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_withdraw_a_suggestion()
    {
        var client = Factory.CreateClient();

        var response = await client.DeleteAsync($"/api/games/spot-suggestions/{SpotSuggestionSeed.LevelTenExplorersPendingCourtyard.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_withdraw_a_suggestion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.DeleteAsync($"/api/games/spot-suggestions/{SpotSuggestionSeed.LevelTenExplorersPendingCourtyard.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
