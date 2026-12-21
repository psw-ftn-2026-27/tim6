using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.SpotBankEntries;
using Games.Domain.SpotSuggestions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Unit.SpotBankEntries;

public class SpotBankEntryTests
{
    private static readonly DateTime ApprovedAt = new(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc);

    private static SpotSuggestion CreatePending() =>
        new(WellKnownUsers.Explorer, new Location(45.2510, 19.8600),
            new SpotContent("Dvorište sa lozom", "Skriveno dvorište.", SpotCategory.Courtyard,
                ["/api/shared/images/dvoriste.jpg"], [new Clue("Potraži kapiju.", null)]),
            new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));

    [Fact]
    public void Pending_suggestion_does_not_enter_the_spot_bank()
    {
        var suggestion = CreatePending();

        var entering = () => new SpotBankEntry(suggestion, ApprovedAt);

        entering.Should().Throw<DomainException>();
    }

    [Fact]
    public void Rejected_suggestion_does_not_enter_the_spot_bank()
    {
        var suggestion = CreatePending();
        suggestion.Reject("Tačka je zatvorena.");

        var entering = () => new SpotBankEntry(suggestion, ApprovedAt);

        entering.Should().Throw<DomainException>();
    }
}
