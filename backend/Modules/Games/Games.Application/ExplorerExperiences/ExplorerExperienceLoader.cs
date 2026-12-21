using Games.Application.ChallengeProgresses;
using Games.Domain.ExplorerExperiences;

namespace Games.Application.ExplorerExperiences;

// The one place a command gets the explorer's total XP before awarding them. Every command that
// awards XP needs the same step, so it lives here instead of being repeated in each service.
public sealed class ExplorerExperienceLoader
{
    private readonly IExplorerExperienceRepository _experienceRepository;
    private readonly IChallengeProgressRepository _progressRepository;

    public ExplorerExperienceLoader(
        IExplorerExperienceRepository experienceRepository,
        IChallengeProgressRepository progressRepository)
    {
        _experienceRepository = experienceRepository;
        _progressRepository = progressRepository;
    }

    // A tourist who has not earned XP since levels were introduced starts from the sum of the XP
    // earned before (P7). The new total is added to the repository and saved with the command.
    public async Task<ExplorerExperience> LoadOrStartAsync(Guid touristId)
    {
        var experience = await _experienceRepository.GetByTouristAsync(touristId);
        if (experience is not null)
        {
            return experience;
        }

        experience = new ExplorerExperience(touristId, await _progressRepository.GetTotalEarnedXpAsync(touristId));
        _experienceRepository.Add(experience);
        return experience;
    }
}
