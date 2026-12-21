using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotSuggestions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Unit.SpotSuggestions;

public class SpotSuggesterTests
{
    private const double MetersPerDegreeOfLatitude = Math.PI * 6_371_000 / 180;

    private static readonly Location Spot = new(45.2510, 19.8600);
    private static readonly ExplorerLevel LevelTen = ExplorerLevel.FromTotalXp(3200);
    private static readonly DateTime SubmittedAt = new(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc);

    private readonly SpotSuggester _suggester = new();

    private static Location MetersNorthOf(Location location, double meters) =>
        new(location.Latitude + meters / MetersPerDegreeOfLatitude, location.Longitude);

    private static SpotSuggestion SuggestionAt(Location location, Guid authorId) =>
        new(authorId, location,
            new SpotContent("Mural sa pticama", "Mural iza pekare.", SpotCategory.Mural,
                ["/api/shared/images/mural.jpg"], [new Clue("Iza pekare.", null), new Clue("Ptice gledaju ka reci.", null)]),
            SubmittedAt.AddDays(-1));

    private static SpotSuggestion ApprovedAt(Location location, Guid authorId)
    {
        var suggestion = SuggestionAt(location, authorId);
        suggestion.Approve(new XpAward(SuggestionReviewer.ApprovalXp, 3200, 3250));
        return suggestion;
    }

    private static SpotSuggestion RejectedAt(Location location, Guid authorId)
    {
        var suggestion = SuggestionAt(location, authorId);
        suggestion.Reject("Mural je prekrečen.");
        return suggestion;
    }

    // Each of the explorer's own suggestions lies far from the suggested spot, so it never blocks it.
    private static Location FarFromSpot(int index) => MetersNorthOf(Spot, 1000 * (index + 1));

    private SpotSuggestion Suggest(ExplorerLevel level, Location position,
        IReadOnlyCollection<SpotSuggestion> authorSuggestions, IReadOnlyCollection<SpotSuggestion> nearbySuggestions) =>
        _suggester.Suggest(new SuggestingExplorer(WellKnownUsers.Explorer, level, position),
            authorSuggestions, nearbySuggestions, Spot,
            new SpotContent("Dvorište sa lozom", "Skriveno dvorište.", SpotCategory.Courtyard,
                ["/api/shared/images/dvoriste.jpg"], [new Clue("Potraži kapiju.", null), new Clue(null, "/api/shared/images/trag.jpg")]),
            SubmittedAt);

    [Fact]
    public void Explorer_at_level_ten_suggests_a_pending_spot()
    {
        var suggestion = Suggest(LevelTen, Spot, [], []);

        suggestion.AuthorId.Should().Be(WellKnownUsers.Explorer);
        suggestion.Location.Should().Be(Spot);
        suggestion.Status.Should().Be(SpotSuggestionStatus.Pending);
    }

    [Fact]
    public void Suggested_spot_keeps_the_exact_moment_it_was_submitted()
    {
        var suggestion = Suggest(LevelTen, Spot, [], []);

        suggestion.SubmittedAt.Should().Be(SubmittedAt);
    }

    [Fact]
    public void Explorer_at_level_nine_cannot_suggest_a_spot()
    {
        var levelNine = ExplorerLevel.FromTotalXp(3199);

        var suggesting = () => Suggest(levelNine, Spot, [], []);

        suggesting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_49_meters_from_the_spot_suggests_it()
    {
        var suggesting = () => Suggest(LevelTen, MetersNorthOf(Spot, 49), [], []);

        suggesting.Should().NotThrow();
    }

    [Fact]
    public void Explorer_51_meters_from_the_spot_cannot_suggest_it()
    {
        var suggesting = () => Suggest(LevelTen, MetersNorthOf(Spot, 51), [], []);

        suggesting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_with_three_pending_suggestions_cannot_suggest_another_spot()
    {
        var authorSuggestions = Enumerable.Range(0, 3)
            .Select(index => SuggestionAt(FarFromSpot(index), WellKnownUsers.Explorer))
            .ToList();

        var suggesting = () => Suggest(LevelTen, Spot, authorSuggestions, []);

        suggesting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_with_two_pending_suggestions_and_any_number_of_decided_ones_suggests_another_spot()
    {
        List<SpotSuggestion> authorSuggestions =
        [
            SuggestionAt(FarFromSpot(0), WellKnownUsers.Explorer),
            SuggestionAt(FarFromSpot(1), WellKnownUsers.Explorer),
            ApprovedAt(FarFromSpot(2), WellKnownUsers.Explorer),
            ApprovedAt(FarFromSpot(3), WellKnownUsers.Explorer),
            RejectedAt(FarFromSpot(4), WellKnownUsers.Explorer),
            RejectedAt(FarFromSpot(5), WellKnownUsers.Explorer)
        ];

        var suggesting = () => Suggest(LevelTen, Spot, authorSuggestions, []);

        suggesting.Should().NotThrow();
    }

    [Fact]
    public void Pending_suggestion_29_meters_away_blocks_the_spot()
    {
        var nearby = SuggestionAt(MetersNorthOf(Spot, 29), WellKnownUsers.SecondExplorer);

        var suggesting = () => Suggest(LevelTen, Spot, [], [nearby]);

        suggesting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approved_suggestion_29_meters_away_blocks_the_spot()
    {
        var nearby = ApprovedAt(MetersNorthOf(Spot, 29), WellKnownUsers.SecondExplorer);

        var suggesting = () => Suggest(LevelTen, Spot, [], [nearby]);

        suggesting.Should().Throw<DomainException>();
    }

    [Fact]
    public void Pending_or_approved_suggestions_31_meters_away_do_not_block_the_spot()
    {
        List<SpotSuggestion> nearby =
        [
            SuggestionAt(MetersNorthOf(Spot, 31), WellKnownUsers.SecondExplorer),
            ApprovedAt(MetersNorthOf(Spot, -31), WellKnownUsers.SecondExplorer)
        ];

        var suggesting = () => Suggest(LevelTen, Spot, [], nearby);

        suggesting.Should().NotThrow();
    }

    [Fact]
    public void Rejected_suggestion_5_meters_away_does_not_block_the_spot()
    {
        var nearby = RejectedAt(MetersNorthOf(Spot, 5), WellKnownUsers.SecondExplorer);

        var suggesting = () => Suggest(LevelTen, Spot, [], [nearby]);

        suggesting.Should().NotThrow();
    }
}
