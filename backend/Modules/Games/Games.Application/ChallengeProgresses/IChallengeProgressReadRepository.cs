using Games.Application.CompletedChallenges;
using Games.Application.ExplorerExperiences;

namespace Games.Application.ChallengeProgresses;

public interface IChallengeProgressReadRepository
{
    Task<List<CompletedChallengeDto>> GetCompletedChallengesByUsersAsync(List<Guid> userIds);
    Task<RecordedXpAwardDto?> GetLastXpAwardAsync(Guid challengeId, Guid touristId);
    // The award recorded when the tourist solved the challenge at exactly that moment; null when they
    // solved it at another moment or not at all.
    Task<RecordedXpAwardDto?> GetXpAwardOfSolutionAtAsync(Guid challengeId, Guid touristId, DateTime solvedAt);
    // The sum of the XP a tourist earned on every challenge, also on deleted ones, for the level of a
    // tourist without a recorded total XP (P7).
    Task<int> GetTotalEarnedXpAsync(Guid touristId);
}
