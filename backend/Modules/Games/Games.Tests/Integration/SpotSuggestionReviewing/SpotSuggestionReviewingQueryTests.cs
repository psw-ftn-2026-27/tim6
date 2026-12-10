using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;
using Games.Tests.Integration.Seeds;
using Shared.Domain;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.SpotSuggestionReviewing;

public class SpotSuggestionReviewingQueryTests : BaseIntegrationTest
{
    public SpotSuggestionReviewingQueryTests(GamesApiFactory factory) : base(factory) { }

    private HttpClient AdministratorClient() => Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

    [Fact]
    public async Task Administrator_sees_only_the_suggestions_that_match_the_text_category_state_and_period_together()
    {
        const string term = "dvori";
        var from = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        var to = new DateTime(2026, 12, 6, 0, 0, 0, DateTimeKind.Utc);
        var query = $"?searchTerm={term}&category=Courtyard&status=Pending"
            + $"&submittedFrom={Uri.EscapeDataString(from.ToString("O"))}&submittedTo={Uri.EscapeDataString(to.ToString("O"))}";

        var page = await AdministratorClient().GetFromJsonAsync<PageResult<SpotSuggestionSummaryDto>>(
            $"/api/games/spot-suggestions{query}", JsonOptions);

        var expectedIds = SpotSuggestionSeed.All
            .Where(suggestion => suggestion.Name.Contains(term, StringComparison.OrdinalIgnoreCase)
                || suggestion.Description.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Where(suggestion => suggestion.Category == SpotCategory.Courtyard)
            .Where(suggestion => suggestion.Status == SpotSuggestionStatus.Pending)
            .Where(suggestion => suggestion.SubmittedAt >= from && suggestion.SubmittedAt <= to)
            .Select(suggestion => suggestion.Id)
            .ToList();
        expectedIds.Should().NotBeEmpty();
        page!.Items.Select(suggestion => suggestion.Id).Should().BeEquivalentTo(expectedIds);
        page.TotalCount.Should().Be(expectedIds.Count);
    }

    [Fact]
    public async Task Administrator_sees_only_the_suggestions_within_the_radius_of_the_point_from_the_nearest()
    {
        var point = new Location(45.2512, 19.8600);
        const double radius = 250;

        var page = await AdministratorClient().GetFromJsonAsync<PageResult<SpotSuggestionSummaryDto>>(
            FormattableString.Invariant($"/api/games/spot-suggestions?latitude={point.Latitude}&longitude={point.Longitude}")
            + FormattableString.Invariant($"&radiusInMeters={radius}&sort=Distance"), JsonOptions);

        var expectedIds = SpotSuggestionSeed.All
            .Where(suggestion => suggestion.Location.DistanceTo(point) <= radius)
            .OrderBy(suggestion => suggestion.Location.DistanceTo(point))
            .Select(suggestion => suggestion.Id)
            .ToList();
        expectedIds.Should().HaveCountGreaterThan(1);
        page!.Items.Select(suggestion => suggestion.Id).Should().Equal(expectedIds);
    }

    [Fact]
    public async Task Detail_shows_the_bank_spot_and_the_challenge_that_is_not_archived_150_meters_away_but_not_those_250_meters_away_or_archived()
    {
        var suggestion = SpotSuggestionSeed.ExplorersPendingSpotAmidTheBank;

        var detail = await AdministratorClient().GetFromJsonAsync<SpotSuggestionDetailDto>(
            $"/api/games/spot-suggestions/{suggestion.Id}", JsonOptions);

        detail!.Id.Should().Be(suggestion.Id);
        detail.SurroundingsRadiusInMeters.Should().Be(SpotSuggestionReviewingQueries.SurroundingsRadiusInMeters);
        detail.NearbySpotBankEntries.Select(entry => entry.Id).Should()
            .Contain(SpotBankEntrySeed.ExplorersSpot150MetersNorth.Id)
            .And.NotContain(SpotBankEntrySeed.ExplorersSpot250MetersNorth.Id);
        detail.NearbyChallenges.Select(challenge => challenge.Id).Should()
            .Contain(QuizSeed.LocatedDraftNearSuggestedSpot.Id)
            .And.NotContain(QuizSeed.ArchivedNearSuggestedSpot.Id)
            .And.NotContain(QuizSeed.RetiredBeyondSuggestedSpot.Id);
    }
}
