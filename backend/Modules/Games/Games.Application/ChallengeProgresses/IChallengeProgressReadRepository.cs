using Games.Application.CompletedChallenges;

namespace Games.Application.ChallengeProgresses;

public interface IChallengeProgressReadRepository
{
    Task<List<CompletedChallengeDto>> GetCompletedChallengesByUsersAsync(List<Guid> userIds);
}
