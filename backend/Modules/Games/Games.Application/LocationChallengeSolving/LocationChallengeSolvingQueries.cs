using Games.Application.ChallengeProgresses;
using Games.Application.ExplorerExperiences;
using Games.Application.LocationChallengeAttempts;
using Games.Application.LocationChallenges;
using Shared.Domain;

namespace Games.Application.LocationChallengeSolving;

public sealed class LocationChallengeSolvingQueries
{
    private readonly ILocationChallengeReadRepository _challengeReadRepository;
    private readonly ILocationChallengeAttemptReadRepository _attemptReadRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;

    public LocationChallengeSolvingQueries(
        ILocationChallengeReadRepository challengeReadRepository,
        ILocationChallengeAttemptReadRepository attemptReadRepository,
        IChallengeProgressReadRepository progressReadRepository)
    {
        _challengeReadRepository = challengeReadRepository;
        _attemptReadRepository = attemptReadRepository;
        _progressReadRepository = progressReadRepository;
    }

    public Task<PageResult<AvailableLocationChallengeDto>> GetAvailableAsync(Guid explorerId, string? searchTerm,
        AvailableLocationChallengeState state, AvailableLocationChallengeSort sort, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _challengeReadRepository.GetAvailableAsync(explorerId, searchTerm, state, sort, page, pageSize);
    }

    // The award is recorded in the explorer's progress only once the attempt is completed, and the
    // level comes from it, so it stays as it was then (P10).
    public async Task<LocationChallengeAttemptDto?> GetAttemptAsync(Guid explorerId, Guid challengeId)
    {
        var attempt = await _attemptReadRepository.GetByChallengeAndExplorerAsync(challengeId, explorerId);
        if (attempt is null)
        {
            return null;
        }

        var award = await _progressReadRepository.GetLastXpAwardAsync(challengeId, explorerId);
        return attempt with
        {
            XpAward = award is null ? null : XpAwardDto.From(award.Amount, award.TotalBefore, award.TotalAfter)
        };
    }
}
