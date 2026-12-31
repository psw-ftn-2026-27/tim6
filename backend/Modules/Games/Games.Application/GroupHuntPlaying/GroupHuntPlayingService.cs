using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.CoinAccounts;
using Games.Application.ExplorerExperiences;
using Games.Application.GroupHuntRuns;
using Games.Application.GroupHunts;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GroupHuntRuns;
using Shared.Domain.Exceptions;

namespace Games.Application.GroupHuntPlaying;

public sealed class GroupHuntPlayingService
{
    private readonly IGroupHuntRunRepository _runRepository;
    private readonly IGroupHuntRepository _huntRepository;
    private readonly IChallengeProgressRepository _progressRepository;
    private readonly ExplorerExperienceLoader _experienceLoader;
    private readonly CoinAccountLoader _accountLoader;
    private readonly GroupHuntPlay _play;
    private readonly IUnitOfWork _unitOfWork;

    public GroupHuntPlayingService(
        IGroupHuntRunRepository runRepository,
        IGroupHuntRepository huntRepository,
        IChallengeProgressRepository progressRepository,
        ExplorerExperienceLoader experienceLoader,
        CoinAccountLoader accountLoader,
        GroupHuntPlay play,
        IUnitOfWork unitOfWork)
    {
        _runRepository = runRepository;
        _huntRepository = huntRepository;
        _progressRepository = progressRepository;
        _experienceLoader = experienceLoader;
        _accountLoader = accountLoader;
        _play = play;
        _unitOfWork = unitOfWork;
    }

    // "I'm here". The progress, experience and coin account of every member (at most six) are always
    // loaded, so the service does not branch on whether the check-in completes the hunt; GroupHuntPlay
    // decides (P9). The run, the progresses, the experiences and the accounts are saved together.
    public async Task CheckInAsync(Guid runId, Guid touristId, LocationDto position)
    {
        var run = await _runRepository.GetByIdAsync(runId)
            ?? throw new NotFoundException($"Group hunt run {runId} does not exist.");
        var hunt = await _huntRepository.GetByIdAsync(run.HuntId)
            ?? throw new NotFoundException($"Group hunt {run.HuntId} does not exist.");
        var progresses = new List<ChallengeProgress>();
        var experiences = new List<ExplorerExperience>();
        var accounts = new List<CoinAccount>();
        foreach (var memberId in run.Members)
        {
            progresses.Add(await LoadOrStartProgressAsync(hunt.Id, memberId));
            var experience = await _experienceLoader.LoadOrStartAsync(memberId);
            experiences.Add(experience);
            accounts.Add(await _accountLoader.LoadOrStartAsync(experience));
        }

        var request = new CheckInRequest(touristId, new Location(position.Latitude, position.Longitude), DateTime.UtcNow);
        _play.CheckIn(run, hunt, progresses, experiences, accounts, request, Random.Shared);
        await _unitOfWork.SaveChangesAsync();
    }

    // A member who has never played the hunt gets a new progress, saved with the command, as in the
    // other challenges.
    private async Task<ChallengeProgress> LoadOrStartProgressAsync(Guid huntId, Guid memberId)
    {
        var progress = await _progressRepository.GetAsync(huntId, memberId);
        if (progress is not null)
        {
            return progress;
        }

        progress = new ChallengeProgress(huntId, memberId);
        _progressRepository.Add(progress);
        return progress;
    }
}
