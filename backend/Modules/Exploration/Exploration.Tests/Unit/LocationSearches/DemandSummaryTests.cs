using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.LocationSearches;

public class DemandSummaryTests
{
    private static DemandSummary CreateSummary(List<TourDifficulty> difficulties, List<string> tags) =>
        new(10, 1, difficulties, tags, []);

    [Fact]
    public void Tour_suggestion_takes_the_most_requested_difficulty_and_the_most_requested_tags()
    {
        var summary = CreateSummary([TourDifficulty.Moderate, TourDifficulty.Easy], ["istorija", "tvrđava", "muzej"]);

        var suggestion = summary.SuggestTour();

        suggestion.Difficulty.Should().Be(TourDifficulty.Moderate);
        suggestion.Tags.Should().Equal("istorija", "tvrđava", "muzej");
    }

    [Fact]
    public void Tour_suggestion_leaves_difficulty_and_tags_empty_when_no_search_in_the_zone_chose_them()
    {
        var summary = CreateSummary([], []);

        var suggestion = summary.SuggestTour();

        suggestion.Difficulty.Should().BeNull();
        suggestion.Tags.Should().BeEmpty();
    }
}
