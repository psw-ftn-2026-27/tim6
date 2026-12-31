using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotSuggestions;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.SpotSuggestionReviewing;

public class SpotSuggestionReviewingCommandTests : BaseIntegrationTest
{
    public SpotSuggestionReviewingCommandTests(GamesApiFactory factory) : base(factory) { }

    private HttpClient AdministratorClient() => Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

    [Fact]
    public async Task Approving_a_pending_suggestion_records_the_award_adds_the_spot_to_the_bank_and_raises_the_authors_xp_by_50()
    {
        var pending = SpotSuggestionSeed.LevelTenExplorersPendingCourtyard;
        var totalXpBefore = ExplorerExperienceSeed.ExperienceOfExplorerAtLevelTen.TotalXp;
        int bankCountBefore;
        using (var arrangeContext = Factory.CreateContext<GamesDbContext>())
        {
            bankCountBefore = arrangeContext.SpotBankEntries.Count();
        }

        var response = await AdministratorClient().PostAsync($"/api/games/spot-suggestions/{pending.Id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.SpotSuggestions.Single(suggestion => suggestion.Id == pending.Id);
        stored.Status.Should().Be(SpotSuggestionStatus.Approved);
        stored.ApprovalAward.Should().Be(new XpAward(50, totalXpBefore, totalXpBefore + 50));
        assertContext.SpotBankEntries.Count().Should().Be(bankCountBefore + 1);
        var entry = assertContext.SpotBankEntries.Single(candidate => candidate.SuggestionId == pending.Id);
        entry.AuthorId.Should().Be(pending.AuthorId);
        entry.Name.Should().Be(pending.Name);
        entry.Location.Should().Be(pending.Location);
        assertContext.ExplorerExperiences.Single(experience => experience.TouristId == pending.AuthorId)
            .TotalXp.Should().Be(totalXpBefore + 50);
    }

    [Fact]
    public async Task Approving_the_suggestion_of_an_author_without_a_recorded_total_xp_gives_them_their_challenge_xp_plus_50()
    {
        var pending = SpotSuggestionSeed.PendingSuggestionOfExplorerWithoutRecordedTotalXp;
        var challengeXp = ChallengeProgressSeed.All
            .Where(progress => progress.TouristId == pending.AuthorId)
            .Sum(progress => progress.EarnedXp);

        var response = await AdministratorClient().PostAsync($"/api/games/spot-suggestions/{pending.Id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.ExplorerExperiences.Single(experience => experience.TouristId == pending.AuthorId)
            .TotalXp.Should().Be(challengeXp + 50);
    }

    [Fact]
    public async Task Approving_an_already_decided_suggestion_adds_no_spot_to_the_bank_and_leaves_the_authors_xp()
    {
        var approved = SpotSuggestionSeed.LevelTenExplorersApprovedMural;
        var totalXpBefore = ExplorerExperienceSeed.ExperienceOfExplorerAtLevelTen.TotalXp;
        int bankCountBefore;
        using (var arrangeContext = Factory.CreateContext<GamesDbContext>())
        {
            bankCountBefore = arrangeContext.SpotBankEntries.Count();
        }

        var response = await AdministratorClient().PostAsync($"/api/games/spot-suggestions/{approved.Id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotBankEntries.Count().Should().Be(bankCountBefore);
        assertContext.ExplorerExperiences.Single(experience => experience.TouristId == approved.AuthorId)
            .TotalXp.Should().Be(totalXpBefore);
    }

    [Fact]
    public async Task Approving_a_suggestion_that_does_not_exist_is_reported_as_missing_and_adds_nothing_to_the_bank()
    {
        int bankCountBefore;
        using (var arrangeContext = Factory.CreateContext<GamesDbContext>())
        {
            bankCountBefore = arrangeContext.SpotBankEntries.Count();
        }

        var response = await AdministratorClient().PostAsync($"/api/games/spot-suggestions/{Guid.NewGuid()}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotBankEntries.Count().Should().Be(bankCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_approve_a_suggestion()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/spot-suggestions/{SpotSuggestionSeed.LevelTenExplorersPendingCourtyard.Id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_approve_a_suggestion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(
            $"/api/games/spot-suggestions/{SpotSuggestionSeed.LevelTenExplorersPendingCourtyard.Id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Rejecting_a_pending_suggestion_stores_it_as_rejected_with_the_reason()
    {
        var pending = SpotSuggestionSeed.LevelTenExplorersPendingCourtyard;
        var rejection = new RejectSpotSuggestionDto("The courtyard is private property.");

        var response = await AdministratorClient().PostAsJsonAsync(
            $"/api/games/spot-suggestions/{pending.Id}/reject", rejection, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.SpotSuggestions.Single(suggestion => suggestion.Id == pending.Id);
        stored.Status.Should().Be(SpotSuggestionStatus.Rejected);
        stored.RejectionReason.Should().Be(rejection.Reason);
    }

    [Fact]
    public async Task Rejecting_without_a_reason_leaves_the_suggestion_pending()
    {
        var pending = SpotSuggestionSeed.LevelTenExplorersPendingCourtyard;

        var response = await AdministratorClient().PostAsJsonAsync(
            $"/api/games/spot-suggestions/{pending.Id}/reject", new RejectSpotSuggestionDto(""), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        var stored = assertContext.SpotSuggestions.Single(suggestion => suggestion.Id == pending.Id);
        stored.Status.Should().Be(SpotSuggestionStatus.Pending);
        stored.RejectionReason.Should().BeNull();
    }

    [Fact]
    public async Task Rejecting_a_suggestion_that_does_not_exist_is_reported_as_missing_and_rejects_nothing()
    {
        int rejectedCountBefore;
        using (var arrangeContext = Factory.CreateContext<GamesDbContext>())
        {
            rejectedCountBefore = arrangeContext.SpotSuggestions.Count(suggestion => suggestion.Status == SpotSuggestionStatus.Rejected);
        }

        var response = await AdministratorClient().PostAsJsonAsync(
            $"/api/games/spot-suggestions/{Guid.NewGuid()}/reject", new RejectSpotSuggestionDto("Not a real spot."), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.SpotSuggestions.Count(suggestion => suggestion.Status == SpotSuggestionStatus.Rejected)
            .Should().Be(rejectedCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_reject_a_suggestion()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/spot-suggestions/{SpotSuggestionSeed.LevelTenExplorersPendingCourtyard.Id}/reject",
            new RejectSpotSuggestionDto("Not a real spot."), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_reject_a_suggestion()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/games/spot-suggestions/{SpotSuggestionSeed.LevelTenExplorersPendingCourtyard.Id}/reject",
            new RejectSpotSuggestionDto("Not a real spot."), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Approving_a_pending_suggestion_gives_its_author_coins_named_after_the_spot()
    {
        var pending = SpotSuggestionSeed.LevelTenExplorersPendingCourtyard;

        var response = await AdministratorClient().PostAsync($"/api/games/spot-suggestions/{pending.Id}/approve", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.CoinAccounts.Single(account => account.TouristId == pending.AuthorId).Changes
            .Select(change => (change.Amount, change.Reason)).Should().BeEquivalentTo(new[]
            {
                (ExplorerExperienceSeed.ExperienceOfExplorerAtLevelTen.TotalXp, new CoinReason(CoinReasonKind.StartingBalance, null)),
                (SuggestionReviewer.ApprovalXp, new CoinReason(CoinReasonKind.ApprovedSpot, pending.Name))
            });
    }
}
