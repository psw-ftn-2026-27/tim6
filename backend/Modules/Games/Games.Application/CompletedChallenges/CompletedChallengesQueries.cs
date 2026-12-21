using Games.Application.ChallengeProgresses;

namespace Games.Application.CompletedChallenges;

public sealed class CompletedChallengesQueries
{
    private readonly IChallengeProgressReadRepository _progressReadRepository;

    public CompletedChallengesQueries(IChallengeProgressReadRepository progressReadRepository)
    {
        _progressReadRepository = progressReadRepository;
    }

    // Every requested user gets a list, an empty one when they have not completed any challenge.
    public async Task<Dictionary<Guid, List<CompletedChallengeDto>>> GetCompletedChallengesByUsersAsync(IEnumerable<Guid> userIds)
    {
        var requestedUserIds = userIds.Distinct().ToList();
        var completedChallenges = await _progressReadRepository.GetCompletedChallengesByUsersAsync(requestedUserIds);

        return requestedUserIds.ToDictionary(
            userId => userId,
            userId => completedChallenges.Where(completed => completed.TouristId == userId).ToList());
    }

    public async Task<List<CompletedChallengeDto>> GetMyCompletedChallengesAsync(Guid touristId)
    {
        var completedChallenges = await GetCompletedChallengesByUsersAsync([touristId]);
        return completedChallenges[touristId];
    }
}
