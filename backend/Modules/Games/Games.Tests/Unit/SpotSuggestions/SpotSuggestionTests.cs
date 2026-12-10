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

    private static List<string> Photos(int count) =>
        Enumerable.Range(1, count).Select(index => $"/api/shared/images/tacka-{index}.jpg").ToList();

    private static List<Clue> Clues(int count) =>
        Enumerable.Range(1, count).Select(index => new Clue($"Trag {index}", null)).ToList();

    private static SpotSuggestion Create(string name, string description, int photoCount, int clueCount) =>
        new(WellKnownUsers.Explorer, name, description, SpotCategory.Courtyard, Spot, Photos(photoCount), Clues(clueCount));

    private static SpotSuggestion CreateValid() => Create("Dvorište sa lozom", "Skriveno dvorište.", 1, 2);

    [Theory]
    [InlineData(1, 0)]
    [InlineData(3, 6)]
    public void Suggestion_with_one_to_three_photos_and_up_to_six_clues_is_pending(int photoCount, int clueCount)
    {
        var suggestion = Create("Dvorište sa lozom", "Skriveno dvorište.", photoCount, clueCount);

        suggestion.Status.Should().Be(SpotSuggestionStatus.Pending);
        suggestion.Photos.Should().HaveCount(photoCount);
        suggestion.Clues.Should().HaveCount(clueCount);
    }

    [Theory]
    [InlineData("", "Skriveno dvorište.")]
    [InlineData("   ", "Skriveno dvorište.")]
    [InlineData("Dvorište sa lozom", "")]
    [InlineData("Dvorište sa lozom", "   ")]
    public void Suggestion_without_a_name_or_a_description_is_rejected(string name, string description)
    {
        var creation = () => Create(name, description, 1, 2);

        creation.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void Suggestion_with_no_photo_or_more_than_three_photos_is_rejected(int photoCount)
    {
        var creation = () => Create("Dvorište sa lozom", "Skriveno dvorište.", photoCount, 2);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Suggestion_with_more_than_six_clues_is_rejected()
    {
        var creation = () => Create("Dvorište sa lozom", "Skriveno dvorište.", 1, 7);

        creation.Should().Throw<DomainException>();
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

        suggestion.Edit(WellKnownUsers.Explorer, "Dvorište sa bunarom", "Dvorište sa starim bunarom.",
            SpotCategory.HistoricSite, Photos(3), Clues(0));

        suggestion.Name.Should().Be("Dvorište sa bunarom");
        suggestion.Description.Should().Be("Dvorište sa starim bunarom.");
        suggestion.Category.Should().Be(SpotCategory.HistoricSite);
        suggestion.Photos.Should().Equal(Photos(3));
        suggestion.Clues.Should().BeEmpty();
        suggestion.Location.Should().Be(Spot);
        suggestion.Status.Should().Be(SpotSuggestionStatus.Pending);
    }

    [Fact]
    public void Another_explorers_suggestion_cannot_be_edited_as_if_it_did_not_exist()
    {
        var suggestion = CreateValid();

        var edit = () => EditValidly(suggestion, WellKnownUsers.SecondExplorer);

        edit.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void Author_cannot_edit_an_approved_suggestion()
    {
        var suggestion = CreateValid();
        suggestion.Approve();

        var edit = () => EditValidly(suggestion, WellKnownUsers.Explorer);

        edit.Should().Throw<DomainException>();
    }

    [Fact]
    public void Author_cannot_edit_a_rejected_suggestion()
    {
        var suggestion = CreateValid();
        suggestion.Reject("Tačka je zatvorena.");

        var edit = () => EditValidly(suggestion, WellKnownUsers.Explorer);

        edit.Should().Throw<DomainException>();
    }

    [Theory]
    [InlineData("", "Skriveno dvorište.", 1, 0)]
    [InlineData("Dvorište sa lozom", "   ", 1, 0)]
    [InlineData("Dvorište sa lozom", "Skriveno dvorište.", 0, 0)]
    [InlineData("Dvorište sa lozom", "Skriveno dvorište.", 4, 0)]
    [InlineData("Dvorište sa lozom", "Skriveno dvorište.", 1, 7)]
    public void Edit_that_breaks_the_composition_rules_is_rejected_and_changes_nothing(
        string name, string description, int photoCount, int clueCount)
    {
        var suggestion = CreateValid();

        var edit = () => suggestion.Edit(WellKnownUsers.Explorer, name, description, SpotCategory.Mural,
            Photos(photoCount), Clues(clueCount));

        edit.Should().Throw<DomainException>();
        suggestion.Name.Should().Be("Dvorište sa lozom");
        suggestion.Category.Should().Be(SpotCategory.Courtyard);
        suggestion.Clues.Should().HaveCount(2);
    }

    private static void EditValidly(SpotSuggestion suggestion, Guid explorerId) =>
        suggestion.Edit(explorerId, "Dvorište sa bunarom", "Dvorište sa starim bunarom.",
            SpotCategory.HistoricSite, Photos(1), Clues(0));
}
