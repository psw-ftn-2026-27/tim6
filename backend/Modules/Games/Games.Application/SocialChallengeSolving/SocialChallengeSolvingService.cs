using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.SocialChallenges;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SocialChallenges;
using Shared.Domain.Exceptions;

namespace Games.Application.SocialChallengeSolving;

public sealed class SocialChallengeSolvingService
{
    private readonly ISocialChallengeRepository _challengeRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly IExplorerExperienceRepository _experienceRepository;
    private readonly ExperienceAwarding _experienceAwarding;
    private readonly IUnitOfWork _unitOfWork;

    public SocialChallengeSolvingService(
        ISocialChallengeRepository challengeRepository,
        IChallengeProgressRepository progressRepository,
        IExplorerExperienceRepository experienceRepository,
        ExperienceAwarding experienceAwarding,
        IUnitOfWork unitOfWork)
    {
        _challengeRepository = challengeRepository;
        _progressRepository = progressRepository;
        _experienceRepository = experienceRepository;
        _experienceAwarding = experienceAwarding;
        _unitOfWork = unitOfWork;
    }

    public async Task ActivateAsync(Guid challengeId, Guid touristId, LocationDto position)
    {
        var challenge = await GetChallengeAsync(challengeId);
        var progress = await _progressRepository.GetAsync(challenge.Id, touristId);
        progress?.EnsureNotSolved();

        challenge.Activate(touristId, new Location(position.Latitude, position.Longitude), DateTime.UtcNow);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task CheckPositionAsync(Guid challengeId, Guid touristId, LocationDto position)
    {
        var challenge = await GetChallengeAsync(challengeId);

        var now = DateTime.UtcNow;
        var solvers = challenge.CheckPosition(touristId, new Location(position.Latitude, position.Longitude), now);

        foreach (var solverId in solvers)
        {
            var progress = await _progressRepository.GetAsync(challenge.Id, solverId);
            if (progress is null)
            {
                progress = new ChallengeProgress(challenge.Id, solverId);
                _progressRepository.Add(progress);
            }
            // A tourist who has not earned XP since levels were introduced starts from what they earned before (P7).
            var experience = await _experienceRepository.GetByTouristAsync(solverId);
            if (experience is null)
            {
                experience = new ExplorerExperience(solverId, await _progressRepository.GetTotalEarnedXpAsync(solverId));
                _experienceRepository.Add(experience);
            }
            _experienceAwarding.Award(progress, experience, challenge.Xp, true, now);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<SocialChallenge> GetChallengeAsync(Guid challengeId)
    {
        var challenge = await _challengeRepository.GetByIdAsync(challengeId);
        if (challenge is null)
        {
            throw new NotFoundException($"Social challenge {challengeId} does not exist.");
        }
        return challenge;
    }
}
