using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GamePlanning;
using Xunit;

namespace Games.Tests.Unit.GamePlanning;

public class GamePlannerTests
{
    private static readonly Location Start = new(45.25, 19.84);
    // About 1566 m east of the start, which is almost 19 minutes of walking.
    private static readonly Location End = new(45.25, 19.86);

    [Fact]
    public void Solved_removed_and_unwanted_theme_challenges_are_left_out()
    {
        var wanted = Candidate("Wanted", 19.845);
        var solved = Candidate("Solved", 19.846) with { IsSolved = true };
        var removed = Candidate("Removed", 19.847);
        var otherTheme = Candidate("Other theme", 19.848) with { Theme = ChallengeTheme.Food };

        var suggestion = new GamePlanner().Suggest(Request(120), [wanted, solved, removed, otherTheme],
            [removed.ChallengeId]);

        suggestion.Challenges.Should().Equal(wanted);
    }

    [Fact]
    public void Challenges_go_from_the_start_to_the_end_and_by_name_at_the_same_place_along_the_route()
    {
        var last = Candidate("A", 19.855);
        var secondByName = Candidate("C", 19.845);
        var firstByName = Candidate("B", 19.845);

        var suggestion = new GamePlanner().Suggest(Request(120), [last, secondByName, firstByName], []);

        suggestion.Challenges.Should().Equal(firstByName, secondByName, last);
    }

    [Fact]
    public void Challenge_that_does_not_fit_is_skipped_and_a_later_one_that_fits_is_taken()
    {
        var first = Candidate("First", 19.845);
        var tooLong = Candidate("Too long", 19.85) with { DurationInMinutes = 45 };
        var later = Candidate("Later", 19.855);

        var suggestion = new GamePlanner().Suggest(Request(60), [first, tooLong, later], []);

        suggestion.Challenges.Should().Equal(first, later);
    }

    // The walk is 19 minutes, so 11 minutes of challenges fill 30 minutes only without the walk to the end.
    [Theory]
    [InlineData(11, PlanOutcome.Plan)]
    [InlineData(12, PlanOutcome.NoChallengeFits)]
    public void Walk_to_the_end_after_the_last_challenge_counts_into_the_time(int durationInMinutes, PlanOutcome outcome)
    {
        var candidate = Candidate("Near the start", 19.841) with { DurationInMinutes = durationInMinutes };

        var suggestion = new GamePlanner().Suggest(Request(30), [candidate], []);

        suggestion.Outcome.Should().Be(outcome);
    }

    [Fact]
    public void Plan_adds_up_walking_at_5_km_per_hour_and_challenge_minutes()
    {
        var first = Candidate("First", 19.845);
        var second = Candidate("Second", 19.855) with { DurationInMinutes = 20 };

        var suggestion = new GamePlanner().Suggest(Request(60), [first, second], []);

        suggestion.WalkingMinutes.Should().Be(19);
        suggestion.ChallengeMinutes.Should().Be(30);
    }

    [Fact]
    public void Plan_with_no_challenge_that_fits_says_so()
    {
        var candidate = Candidate("Too long", 19.85) with { DurationInMinutes = 60 };

        var suggestion = new GamePlanner().Suggest(Request(30), [candidate], []);

        suggestion.Outcome.Should().Be(PlanOutcome.NoChallengeFits);
        suggestion.Challenges.Should().BeEmpty();
    }

    [Fact]
    public void Route_that_does_not_fit_is_reported_instead_of_no_challenge_fitting()
    {
        var suggestion = new GamePlanner().Suggest(Request(15), [Candidate("Any", 19.85)], []);

        suggestion.Outcome.Should().Be(PlanOutcome.RouteDoesNotFit);
        suggestion.Challenges.Should().BeEmpty();
    }

    private static PlanRequest Request(int availableMinutes)
    {
        return new PlanRequest(Start, End, availableMinutes, [ChallengeTheme.Calm]);
    }

    // A calm ten-minute challenge on the route.
    private static PlanCandidate Candidate(string name, double longitude)
    {
        return new PlanCandidate(Guid.NewGuid(), name, new Location(45.25, longitude), ChallengeTheme.Calm, 10, false);
    }
}
