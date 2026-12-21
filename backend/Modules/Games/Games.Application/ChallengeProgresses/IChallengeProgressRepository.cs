using Games.Domain.ChallengeProgresses;

namespace Games.Application.ChallengeProgresses;

public interface IChallengeProgressRepository
{
    Task<ChallengeProgress?> GetAsync(Guid challengeId, Guid touristId);
    // The sum of the XP a tourist earned on every challenge, also on deleted ones, from which the
    // first award to a tourist starts their total XP (P7). By backend/AGENTS.md a command depends only
    // on I<Aggregate>Repository, so this method is a deliberate exception to the rule that a write
    // repository returns aggregates. The level query reads the same sum through
    // IChallengeProgressReadRepository.
    Task<int> GetTotalEarnedXpAsync(Guid touristId);
    void Add(ChallengeProgress progress);
}
