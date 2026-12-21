using Games.Application.CompletedChallenges;
using Games.Application.ExplorerExperiences;

namespace Games.Application.ChallengeProgresses;

public interface IChallengeProgressReadRepository
{
    Task<List<CompletedChallengeDto>> GetCompletedChallengesByUsersAsync(List<Guid> userIds);
    Task<RecordedXpAwardDto?> GetLastXpAwardAsync(Guid challengeId, Guid touristId);
    // The sum of the XP a tourist earned on every challenge, also on deleted ones, for the level of a
    // tourist without a recorded total XP (P7).
    Task<int> GetTotalEarnedXpAsync(Guid touristId);
}
