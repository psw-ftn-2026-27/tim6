using Games.Application.ChallengeProgresses;
using Games.Application.ExplorerExperiences;
using Games.Application.GamePlans;
using Games.Application.LocationChallengeAttempts;
using Games.Application.LocationChallenges;
using Shared.Domain;

namespace Games.Application.LocationChallengeSolving;

public sealed class LocationChallengeSolvingQueries
{
    private readonly ILocationChallengeReadRepository _challengeReadRepository;
    private readonly ILocationChallengeAttemptReadRepository _attemptReadRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;
    private readonly IGamePlanReadRepository _planReadRepository;

    public LocationChallengeSolvingQueries(
        ILocationChallengeReadRepository challengeReadRepository,
        ILocationChallengeAttemptReadRepository attemptReadRepository,
        IChallengeProgressReadRepository progressReadRepository,
        IGamePlanReadRepository planReadRepository)
    {
        _challengeReadRepository = challengeReadRepository;
        _attemptReadRepository = attemptReadRepository;
        _progressReadRepository = progressReadRepository;
        _planReadRepository = planReadRepository;
    }

    public Task<PageResult<AvailableLocationChallengeDto>> GetAvailableAsync(Guid explorerId,
        AvailableLocationChallengeQuery query)
    {
        var clampedQuery = query with
        {
            Page = Math.Max(query.Page, 1),
            PageSize = Math.Clamp(query.PageSize, 1, 100)
        };

        return _challengeReadRepository.GetAvailableAsync(explorerId, clampedQuery);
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
        var bonus = await _planReadRepository.GetBonusCompletedByAsync(explorerId, challengeId);
        return attempt with
        {
            XpAward = award is null ? null : XpAwardDto.From(award.Amount, award.TotalBefore, award.TotalAfter, award.Coins),
            PlanBonus = bonus is null ? null : XpAwardDto.From(bonus.Amount, bonus.TotalBefore, bonus.TotalAfter, bonus.Coins)
        };
    }
}
