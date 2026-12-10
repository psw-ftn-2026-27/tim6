using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain.Exceptions;
using Xunit;

namespace Exploration.Tests.Unit.QuestionnaireAnswers;

public class QuestionnaireResultsTests
{
    private static readonly Guid QuestionnaireId = Guid.NewGuid();

    private readonly QuestionnaireResultsCalculator _calculator = new();

    private static QuestionnaireAnswer CreateAnswer(List<TourDifficulty> difficulties, List<string> tags) =>
        new(QuestionnaireId, Guid.NewGuid(), difficulties, tags, new Location(45.2551, 19.8451), TransportMode.Walking);

    private static List<QuestionnaireAnswer> CreateAnswers(int count) =>
        Enumerable.Range(0, count).Select(_ => CreateAnswer([TourDifficulty.Easy], ["istorija"])).ToList();

    [Theory]
    [InlineData(4, false)]
    [InlineData(5, true)]
    public void Tour_suggestion_exists_only_with_at_least_five_answers(int answerCount, bool hasTourSuggestion)
    {
        var results = _calculator.Calculate(CreateAnswers(answerCount));

        results.HasTourSuggestion.Should().Be(hasTourSuggestion);
    }

    [Fact]
    public void Questionnaire_with_four_answers_cannot_suggest_a_tour()
    {
        var results = _calculator.Calculate(CreateAnswers(4));

        var suggestion = () => results.SuggestTour();

        suggestion.Should().Throw<DomainException>();
    }

    [Fact]
    public void Tour_suggestion_picks_the_most_voted_difficulty_and_three_most_voted_tags()
    {
        var results = _calculator.Calculate(
        [
            CreateAnswer([TourDifficulty.Easy, TourDifficulty.Moderate], ["vino", "istorija"]),
            CreateAnswer([TourDifficulty.Moderate], ["istorija", "priroda"]),
            CreateAnswer([TourDifficulty.Hard, TourDifficulty.Moderate], ["istorija", "priroda", "arhitektura"]),
            CreateAnswer([TourDifficulty.Hard], ["priroda", "vino"]),
            CreateAnswer([TourDifficulty.Moderate], ["istorija", "muzej"])
        ]);

        var suggestion = results.SuggestTour();

        suggestion.Difficulty.Should().Be(TourDifficulty.Moderate);
        suggestion.Tags.Should().Equal("istorija", "priroda", "vino");
    }

    [Fact]
    public void Tour_suggestion_with_fewer_than_three_distinct_tags_suggests_all_tags()
    {
        var results = _calculator.Calculate(
        [
            CreateAnswer([TourDifficulty.Easy], ["istorija"]),
            CreateAnswer([TourDifficulty.Easy], ["istorija", "priroda"]),
            CreateAnswer([TourDifficulty.Easy], ["priroda"]),
            CreateAnswer([TourDifficulty.Easy], ["istorija"]),
            CreateAnswer([TourDifficulty.Easy], ["istorija"])
        ]);

        var suggestion = results.SuggestTour();

        suggestion.Tags.Should().Equal("istorija", "priroda");
    }
}
