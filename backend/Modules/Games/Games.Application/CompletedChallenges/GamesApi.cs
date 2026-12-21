using Games.Contracts;

namespace Games.Application.CompletedChallenges;

public sealed class GamesApi : IGamesApi
{
    private readonly CompletedChallengesQueries _completedChallengesQueries;

    public GamesApi(CompletedChallengesQueries completedChallengesQueries)
    {
        _completedChallengesQueries = completedChallengesQueries;
    }

    public async Task<Dictionary<Guid, List<CompletedChallengeSummary>>> GetCompletedChallengesByUsersAsync(IEnumerable<Guid> userIds)
    {
        var completedChallenges = await _completedChallengesQueries.GetCompletedChallengesByUsersAsync(userIds);

        return completedChallenges.ToDictionary(
            entry => entry.Key,
            entry => entry.Value
                .Select(completed => new CompletedChallengeSummary(completed.ChallengeId, completed.Name))
                .ToList());
    }
}
