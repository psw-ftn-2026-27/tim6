using Games.Application.CompletedChallenges;
using Games.Application.ExplorerExperiences;

namespace Games.Application.ChallengeProgresses;

public interface IChallengeProgressReadRepository
{
    Task<List<CompletedChallengeDto>> GetCompletedChallengesByUsersAsync(List<Guid> userIds);
    Task<RecordedXpAwardDto?> GetLastXpAwardAsync(Guid challengeId, Guid touristId);
}
