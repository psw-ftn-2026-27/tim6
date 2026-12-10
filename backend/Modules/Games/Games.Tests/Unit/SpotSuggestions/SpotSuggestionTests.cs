using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.SpotSuggestions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Unit.SpotSuggestions;

public class SpotSuggestionTests
{
    private static readonly Location Spot = new(45.2510, 19.8600);
    private static readonly DateTime SubmittedAt = new(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc);

    private static List<string> Photos(int count) =>
        Enumerable.Range(1, count).Select(index => $"/api/shared/images/tacka-{index}.jpg").ToList();

    private static List<Clue> Clues(int count) =>
        Enumerable.Range(1, count).Select(index => new Clue($"Trag {index}", null)).ToList();

    private static SpotSuggestion CreateValid() =>
        new(WellKnownUsers.Explorer, Spot,
            new SpotContent("Dvorište sa lozom", "Skriveno dvorište.", SpotCategory.Courtyard, Photos(1), Clues(2)),
            SubmittedAt);

    private static SpotContent EditedContent() =>
        new("Dvorište sa bunarom", "Dvorište sa starim bunarom.", SpotCategory.HistoricSite, Photos(3), Clues(0));

    [Fact]
    public void New_suggestion_is_pending_with_its_content()
    {
        var suggestion = CreateValid();

        suggestion.Status.Should().Be(SpotSuggestionStatus.Pending);
        suggestion.Name.Should().Be("Dvorište sa lozom");
        suggestion.Photos.Should().HaveCount(1);
        suggestion.Clues.Should().HaveCount(2);
    }

    [Fact]
    public void Author_can_withdraw_a_pending_suggestion()
    {
        var suggestion = CreateValid();

        var withdrawal = () => suggestion.EnsureCanBeWithdrawnBy(WellKnownUsers.Explorer);

        withdrawal.Should().NotThrow();
    }

    [Fact]
    public void Another_explorers_suggestion_cannot_be_withdrawn_as_if_it_did_not_exist()
    {
        var suggestion = CreateValid();

        var withdrawal = () => suggestion.EnsureCanBeWithdrawnBy(WellKnownUsers.SecondExplorer);

        withdrawal.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void Author_cannot_withdraw_an_approved_suggestion()
    {
        var suggestion = CreateValid();
        suggestion.Approve();

        var withdrawal = () => suggestion.EnsureCanBeWithdrawnBy(WellKnownUsers.Explorer);

        withdrawal.Should().Throw<DomainException>();
    }

    [Fact]
    public void Author_cannot_withdraw_a_rejected_suggestion()
    {
        var suggestion = CreateValid();
        suggestion.Reject("Tačka je zatvorena.");

        var withdrawal = () => suggestion.EnsureCanBeWithdrawnBy(WellKnownUsers.Explorer);

        withdrawal.Should().Throw<DomainException>();
    }

    [Fact]
    public void Author_edits_a_pending_suggestion_and_may_leave_it_without_clues()
    {
        var suggestion = CreateValid();

        suggestion.Edit(WellKnownUsers.Explorer, EditedContent());

        suggestion.Name.Should().Be("Dvorište sa bunarom");
        suggestion.Description.Should().Be("Dvorište sa starim bunarom.");
        suggestion.Category.Should().Be(SpotCategory.HistoricSite);
        suggestion.Photos.Should().Equal(Photos(3));
        suggestion.Clues.Should().BeEmpty();
        suggestion.Location.Should().Be(Spot);
        suggestion.SubmittedAt.Should().Be(SubmittedAt);
        suggestion.Status.Should().Be(SpotSuggestionStatus.Pending);
    }

    [Fact]
    public void Another_explorers_suggestion_cannot_be_edited_as_if_it_did_not_exist()
    {
        var suggestion = CreateValid();

        var edit = () => suggestion.Edit(WellKnownUsers.SecondExplorer, EditedContent());

        edit.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void Author_cannot_edit_an_approved_suggestion()
    {
        var suggestion = CreateValid();
        suggestion.Approve();

        var edit = () => suggestion.Edit(WellKnownUsers.Explorer, EditedContent());

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Author_cannot_edit_a_rejected_suggestion()
    {
        var suggestion = CreateValid();
        suggestion.Reject("Tačka je zatvorena.");

        var edit = () => suggestion.Edit(WellKnownUsers.Explorer, EditedContent());

        edit.Should().Throw<DomainException>();
    }
}
