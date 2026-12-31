using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Application.GamePlanning;
using Games.Application.LocationChallengeAttempts;
using Games.Application.LocationChallenges;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.LocationChallengeAttempts;
using Games.Domain.LocationChallenges;
using Shared.Domain.Exceptions;

namespace Games.Application.LocationChallengeSolving;

public sealed class LocationChallengeSolvingService
{
    private readonly ILocationChallengeRepository _challengeRepository;
    private readonly ILocationChallengeAttemptRepository _attemptRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly LocationChallengeSolver _solver;
    private readonly ExperienceAwarding _experienceAwarding;
    private readonly ActivePlanSettlement _planSettlement;
    private readonly IUnitOfWork _unitOfWork;

    public LocationChallengeSolvingService(
        ILocationChallengeRepository challengeRepository,
        ILocationChallengeAttemptRepository attemptRepository,
        IChallengeProgressRepository progressRepository,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        LocationChallengeSolver solver,
        ExperienceAwarding experienceAwarding,
        ActivePlanSettlement planSettlement,
        IUnitOfWork unitOfWork)
    {
        _challengeRepository = challengeRepository;
        _attemptRepository = attemptRepository;
        _progressRepository = progressRepository;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
        _solver = solver;
        _experienceAwarding = experienceAwarding;
        _planSettlement = planSettlement;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ActivateAsync(Guid explorerId, Guid challengeId, LocationDto position)
    {
        var challenge = await GetChallengeAsync(challengeId);
        var existingAttempt = await _attemptRepository.GetByChallengeAndExplorerAsync(challengeId, explorerId);
        var extraMeters = Random.Shared.NextDouble() * LocationChallengeSolver.MaxExtraMeters;

        var attempt = _solver.Activate(challenge, existingAttempt, explorerId,
            new Location(position.Latitude, position.Longitude), extraMeters);
        if (attempt != existingAttempt)
        {
            _attemptRepository.Add(attempt);
        }
        await _unitOfWork.SaveChangesAsync();

        return attempt.Id;
    }

    public async Task CheckLocationAsync(Guid explorerId, Guid challengeId, LocationDto position)
    {
        var challenge = await GetChallengeAsync(challengeId);
        var attempt = await _attemptRepository.GetByChallengeAndExplorerAsync(challengeId, explorerId);
        if (attempt is null)
        {
            throw new NotFoundException($"You have not activated location challenge {challengeId}.");
        }

        _solver.CheckLocation(challenge, attempt, new Location(position.Latitude, position.Longitude));
        // The check that reveals the last hidden point completes the attempt; its XP is recorded
        // in the explorer's progress, like for every other kind of challenge, and may end their plan.
        List<Guid> endedPlanIds = [];
        if (attempt.CompletedAt is DateTime completedAt)
        {
            var progress = await _progressRepository.GetAsync(challenge.Id, explorerId);
            if (progress is null)
            {
                progress = new ChallengeProgress(challenge.Id, explorerId);
                _progressRepository.Add(progress);
            }
            var experience = await _experienceLoader.LoadOrStartAsync(explorerId);
            var account = await _accountLoader.LoadOrStartAsync(experience);
            _experienceAwarding.Award(progress, experience, account, challenge.Name, challenge.Xp, true, completedAt);
            endedPlanIds = await _planSettlement.SettleAfterSolvingAsync(progress, experience, account);
        }
        await _unitOfWork.SaveChangesAsync();

        await _planSettlement.CancelDeadlinesAsync(endedPlanIds);
    }

    private async Task<LocationChallenge> GetChallengeAsync(Guid challengeId)
    {
        var challenge = await _challengeRepository.GetByIdAsync(challengeId);
        if (challenge is null)
        {
            throw new NotFoundException($"Location challenge {challengeId} does not exist.");
        }
        return challenge;
    }
}
