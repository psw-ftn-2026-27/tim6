using Games.Application.ChallengeProgresses;
using Games.Domain.ExplorerExperiences;

namespace Games.Application.ExplorerExperiences;

public sealed class ExplorerExperiencesQueries
{
    private readonly IExplorerExperienceReadRepository _experienceReadRepository;
    private readonly IChallengeProgressReadRepository _progressReadRepository;

    public ExplorerExperiencesQueries(
        IExplorerExperienceReadRepository experienceReadRepository,
        IChallengeProgressReadRepository progressReadRepository)
    {
        _experienceReadRepository = experienceReadRepository;
        _progressReadRepository = progressReadRepository;
    }

    // A tourist who has not earned XP since levels were introduced has no recorded total yet, so
    // their level comes from the sum of the XP earned on challenges (P7).
    public async Task<ExplorerLevelDto> GetMyLevelAsync(Guid touristId)
    {
        var totalXp = await _experienceReadRepository.GetTotalXpAsync(touristId)
            ?? await _progressReadRepository.GetTotalEarnedXpAsync(touristId);

        var level = ExplorerLevel.FromTotalXp(totalXp);
        return new ExplorerLevelDto(totalXp, level.Number, level.Title, level.Threshold, level.NextThreshold);
    }
}
