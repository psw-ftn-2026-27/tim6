using Games.Domain.ChallengeProgresses;

namespace Games.Application.ChallengeProgresses;

public interface IChallengeProgressRepository
{
    Task<ChallengeProgress?> GetAsync(Guid challengeId, Guid touristId);
    // The sum of the XP a tourist earned on every challenge, also on deleted ones. It is the one place
    // that sums it, for the first award to a tourist and for the level of a tourist without one (P7).
    Task<int> GetTotalEarnedXpAsync(Guid touristId);
    void Add(ChallengeProgress progress);
}
