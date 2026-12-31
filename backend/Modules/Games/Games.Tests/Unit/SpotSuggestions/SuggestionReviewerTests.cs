using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotSuggestions;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Unit.SpotSuggestions;

public class SuggestionReviewerTests
{
    private static readonly DateTime Now = new(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);

    private readonly SuggestionReviewer _reviewer = new();

    private static SpotSuggestion CreatePending() =>
        new(WellKnownUsers.Explorer, new Location(45.2510, 19.8600),
            new SpotContent("Dvorište sa lozom", "Skriveno dvorište.", SpotCategory.Courtyard,
                ["/api/shared/images/dvoriste.jpg"], [new Clue("Potraži kapiju.", null)]),
            new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));

    [Fact]
    public void Approving_gives_the_author_exactly_50_xp_and_50_coins_and_records_the_same_award_on_the_suggestion()
    {
        var suggestion = CreatePending();
        var authorExperience = new ExplorerExperience(WellKnownUsers.Explorer, 3200);
        var authorAccount = new CoinAccount(WellKnownUsers.Explorer, 3200);

        _reviewer.Approve(suggestion, authorExperience, authorAccount, Now);

        authorExperience.TotalXp.Should().Be(3250);
        suggestion.ApprovalAward.Should().Be(new XpAward(50, 3200, 3250));
        authorAccount.Balance().Should().Be(3250);
    }
}
