using Games.Application.ChallengeProgresses;
using Games.Domain.ExplorerExperiences;

namespace Games.Application.ExplorerExperiences;

public sealed class ExplorerExperiencesQueries
{
    private readonly IExplorerExperienceRepository _experienceRepository;
    private readonly IChallengeProgressRepository _progressRepository;

    public ExplorerExperiencesQueries(
        IExplorerExperienceRepository experienceRepository,
        IChallengeProgressRepository progressRepository)
    {
        _experienceRepository = experienceRepository;
        _progressRepository = progressRepository;
    }

    // A tourist who has not earned XP since levels were introduced has no recorded total yet, so
    // their level comes from the sum of the XP earned on challenges (P7).
    public async Task<ExplorerLevelDto> GetMyLevelAsync(Guid touristId)
    {
        var experience = await _experienceRepository.GetByTouristAsync(touristId);
        var totalXp = experience?.TotalXp ?? await _progressRepository.GetTotalEarnedXpAsync(touristId);

        var level = ExplorerLevel.FromTotalXp(totalXp);
        return new ExplorerLevelDto(totalXp, level.Number, level.Title, level.Threshold, level.NextThreshold);
    }
}
