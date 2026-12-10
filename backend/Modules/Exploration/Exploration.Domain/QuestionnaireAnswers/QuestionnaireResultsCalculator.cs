using Exploration.Domain.Tours;

namespace Exploration.Domain.QuestionnaireAnswers;

public sealed class QuestionnaireResultsCalculator
{
    private const double AreaRadiusInMeters = 2_000;

    public QuestionnaireResults Calculate(List<QuestionnaireAnswer> answers)
    {
        var answersBySubmission = answers.OrderBy(answer => answer.SubmittedAt).ToList();

        return new QuestionnaireResults(
            answersBySubmission.Count,
            CountDifficultyVotes(answersBySubmission),
            CountTagVotes(answersBySubmission),
            CountTransportVotes(answersBySubmission),
            answersBySubmission.Count(answer => answer.Transport is null),
            FindMostRequestedArea(answersBySubmission));
    }

    private static List<DifficultyVote> CountDifficultyVotes(List<QuestionnaireAnswer> answersBySubmission)
    {
        return answersBySubmission
            .SelectMany(answer => answer.Difficulties)
            .GroupBy(difficulty => difficulty)
            .Select(group => new DifficultyVote(group.Key, group.Count()))
            .OrderByDescending(vote => vote.Count)
            .ToList();
    }

    private static List<TagVote> CountTagVotes(List<QuestionnaireAnswer> answersBySubmission)
    {
        return answersBySubmission
            .SelectMany(answer => answer.Tags)
            .GroupBy(tag => tag)
            .Select(group => new TagVote(group.Key, group.Count()))
            .OrderByDescending(vote => vote.Count)
            .ToList();
    }

    private static List<TransportVote> CountTransportVotes(List<QuestionnaireAnswer> answers)
    {
        return Enum.GetValues<TransportMode>()
            .Select(transport => new TransportVote(transport, answers.Count(answer => answer.Transport == transport)))
            .ToList();
    }

    private static MostRequestedArea? FindMostRequestedArea(List<QuestionnaireAnswer> answersBySubmission)
    {
        MostRequestedArea? mostRequested = null;
        var mostRequestedAverageDistance = 0.0;
        foreach (var center in answersBySubmission)
        {
            var distancesInArea = answersBySubmission
                .Select(answer => center.Location.DistanceTo(answer.Location))
                .Where(distance => distance <= AreaRadiusInMeters)
                .ToList();
            var averageDistance = distancesInArea.Average();

            if (mostRequested is null
                || distancesInArea.Count > mostRequested.AnswerCount
                || (distancesInArea.Count == mostRequested.AnswerCount && averageDistance < mostRequestedAverageDistance))
            {
                mostRequested = new MostRequestedArea(center.Location, distancesInArea.Count);
                mostRequestedAverageDistance = averageDistance;
            }
        }

        return mostRequested;
    }
}
