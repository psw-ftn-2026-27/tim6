using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.CoinAccounts;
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
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly ExperienceAwarding _experienceAwarding;
    private readonly IUnitOfWork _unitOfWork;

    public SocialChallengeSolvingService(
        ISocialChallengeRepository challengeRepository,
        IChallengeProgressRepository progressRepository,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        ExperienceAwarding experienceAwarding,
        IUnitOfWork unitOfWork)
    {
        _challengeRepository = challengeRepository;
        _progressRepository = progressRepository;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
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
            var experience = await _experienceLoader.LoadOrStartAsync(solverId);
            var account = await _accountLoader.LoadOrStartAsync(experience);
            _experienceAwarding.Award(progress, experience, account, challenge.Name, challenge.Xp, true, now);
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
