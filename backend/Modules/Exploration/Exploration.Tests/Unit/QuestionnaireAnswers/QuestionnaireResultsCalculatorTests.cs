using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using FluentAssertions;
using Xunit;

namespace Exploration.Tests.Unit.QuestionnaireAnswers;

public class QuestionnaireResultsCalculatorTests
{
    private static readonly Guid QuestionnaireId = Guid.NewGuid();

    private readonly QuestionnaireResultsCalculator _calculator = new();

    private static QuestionnaireAnswer CreateAnswer(Location location) =>
        new(QuestionnaireId, Guid.NewGuid(), [TourDifficulty.Easy], ["istorija"], location, TransportMode.Walking);

    private static QuestionnaireAnswer CreateAnswer(List<TourDifficulty> difficulties, List<string> tags, TransportMode? transport) =>
        new(QuestionnaireId, Guid.NewGuid(), difficulties, tags, new Location(45.2551, 19.8451), transport);

    [Fact]
    public void Questionnaire_without_answers_has_no_most_requested_area()
    {
        var results = _calculator.Calculate([]);

        results.MostRequestedArea.Should().BeNull();
    }

    [Fact]
    public void Single_answer_is_its_own_most_requested_area()
    {
        var answer = CreateAnswer(new Location(45.2551, 19.8451));

        var results = _calculator.Calculate([answer]);

        results.MostRequestedArea.Should().Be(new MostRequestedArea(answer.Location, 1));
    }

    [Fact]
    public void Area_around_densely_grouped_answers_wins_and_does_not_count_an_answer_farther_than_two_kilometers()
    {
        var distantFirst = CreateAnswer(new Location(44.8125, 20.4612));
        var distantSecond = CreateAnswer(new Location(44.8130, 20.4612));
        var groupedFirst = CreateAnswer(new Location(45.2551, 19.8451));
        var groupedSecond = CreateAnswer(new Location(45.2551, 19.8451));
        var groupedThird = CreateAnswer(new Location(45.2551, 19.8451));
        var justOutside = CreateAnswer(new Location(45.2741, 19.8451));

        var results = _calculator.Calculate([distantFirst, distantSecond, groupedFirst, groupedSecond, groupedThird, justOutside]);

        results.MostRequestedArea.Should().Be(new MostRequestedArea(groupedFirst.Location, 3));
    }

    [Fact]
    public void Among_tied_areas_wins_the_one_whose_answers_are_closer_to_its_center()
    {
        var west = CreateAnswer(new Location(45.2551, 19.8451));
        var east = CreateAnswer(new Location(45.2551, 19.8651));
        var middle = CreateAnswer(new Location(45.2551, 19.8551));

        var results = _calculator.Calculate([west, east, middle]);

        results.MostRequestedArea.Should().Be(new MostRequestedArea(middle.Location, 3));
    }

    [Fact]
    public void Among_areas_tied_on_distance_wins_the_one_around_the_earlier_answer()
    {
        var earlier = CreateAnswer(new Location(45.2551, 19.8451));
        var later = CreateAnswer(new Location(45.2551, 19.8551));

        var results = _calculator.Calculate([earlier, later]);

        results.MostRequestedArea.Should().Be(new MostRequestedArea(earlier.Location, 2));
    }

    [Fact]
    public void Difficulties_and_tags_are_ordered_by_votes_with_the_earlier_value_first_on_a_tie()
    {
        var first = CreateAnswer([TourDifficulty.Hard, TourDifficulty.Easy], ["vino", "istorija"], TransportMode.Car);
        var second = CreateAnswer([TourDifficulty.Moderate, TourDifficulty.Easy], ["priroda", "istorija"], TransportMode.Car);

        var results = _calculator.Calculate([first, second]);

        results.DifficultyVotes.Should().Equal(
            new DifficultyVote(TourDifficulty.Easy, 2),
            new DifficultyVote(TourDifficulty.Hard, 1),
            new DifficultyVote(TourDifficulty.Moderate, 1));
        results.TagVotes.Should().Equal(
            new TagVote("istorija", 2),
            new TagVote("vino", 1),
            new TagVote("priroda", 1));
    }

    [Fact]
    public void Answers_without_transport_are_counted_separately_in_the_transport_distribution()
    {
        var walking = CreateAnswer([TourDifficulty.Easy], ["istorija"], TransportMode.Walking);
        var car = CreateAnswer([TourDifficulty.Easy], ["istorija"], TransportMode.Car);
        var withoutTransport = CreateAnswer([TourDifficulty.Easy], ["istorija"], null);
        var secondWithoutTransport = CreateAnswer([TourDifficulty.Easy], ["istorija"], null);

        var results = _calculator.Calculate([walking, car, withoutTransport, secondWithoutTransport]);

        results.TransportVotes.Should().Equal(
            new TransportVote(TransportMode.Walking, 1),
            new TransportVote(TransportMode.Bicycle, 0),
            new TransportVote(TransportMode.Car, 1));
        results.WithoutTransportCount.Should().Be(2);
    }
}
