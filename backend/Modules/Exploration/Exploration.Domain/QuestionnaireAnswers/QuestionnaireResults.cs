using Shared.Domain.Exceptions;

namespace Exploration.Domain.QuestionnaireAnswers;

public sealed record QuestionnaireResults(
    int AnswerCount,
    List<DifficultyVote> DifficultyVotes,
    List<TagVote> TagVotes,
    List<TransportVote> TransportVotes,
    int WithoutTransportCount,
    MostRequestedArea? MostRequestedArea)
{
    private const int MinAnswerCountForTourSuggestion = 5;
    private const int MaxSuggestedTagCount = 3;

    public bool HasTourSuggestion => AnswerCount >= MinAnswerCountForTourSuggestion;

    public TourSuggestion SuggestTour()
    {
        if (!HasTourSuggestion)
        {
            throw new DomainException($"A tour suggestion requires at least {MinAnswerCountForTourSuggestion} answers.");
        }

        return new TourSuggestion(
            DifficultyVotes[0].Difficulty,
            TagVotes.Take(MaxSuggestedTagCount).Select(vote => vote.Tag).ToList(),
            MostRequestedArea!.Center);
    }
}
