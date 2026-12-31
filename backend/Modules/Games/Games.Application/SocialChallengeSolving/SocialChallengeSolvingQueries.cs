using Games.Application.ChallengeProgresses;
using Games.Application.Challenges;
using Games.Application.ExplorerExperiences;
using Games.Application.SocialChallenges;
using Games.Domain.SocialChallenges;
using Shared.Domain.Exceptions;

namespace Games.Application.SocialChallengeSolving;

public sealed class SocialChallengeSolvingQueries
{
    private readonly ISocialChallengeRepository _challengeRepository;
    private readonly IChallengeProgressRepository _progressRepository;

    public SocialChallengeSolvingQueries(
        ISocialChallengeRepository challengeRepository,
        IChallengeProgressRepository progressRepository)
    {
        _challengeRepository = challengeRepository;
        _progressRepository = progressRepository;
    }

    // A tourist who solved the challenge sees the earned XP and the exit message; everyone else
    // sees their place in the active run. Whether the window is open and the run still going is
    // decided by the challenge in RunStateFor.
    public async Task<SocialChallengeRunStateDto> GetRunStateAsync(Guid challengeId, Guid touristId)
    {
        var challenge = await _challengeRepository.GetByIdAsync(challengeId);
        if (challenge is null)
        {
            throw new NotFoundException($"Social challenge {challengeId} does not exist.");
        }
        var progress = await _progressRepository.GetAsync(challenge.Id, touristId);

        var runState = challenge.RunStateFor(touristId, DateTime.UtcNow);
        var solved = progress is not null && progress.IsSolved();
        // The progress is already loaded to tell whether the tourist solved the challenge, so the award
        // recorded in it is read from there.
        var award = solved ? progress!.LastXpAward : null;

        return new SocialChallengeRunStateDto(
            challenge.Id,
            challenge.Name,
            challenge.Location is null ? null : new LocationDto(challenge.Location.Latitude, challenge.Location.Longitude),
            challenge.RangeInMeters,
            challenge.TimeWindow.Start,
            challenge.TimeWindow.End,
            StatusFor(solved, runState),
            runState.ActiveCount,
            challenge.RequiredPeople,
            solved ? progress!.EarnedXp : null,
            solved ? challenge.ExitMessage : null,
            award is null ? null : XpAwardDto.From(award.Amount, award.TotalBefore, award.TotalAfter, award.Coins));
    }

    // A solved challenge stays solved whatever the run is doing now.
    private static SolvingStatus StatusFor(bool solved, RunState runState)
    {
        if (solved)
        {
            return SolvingStatus.Solved;
        }
        return runState.Status switch
        {
            RunStatus.Active => SolvingStatus.Active,
            RunStatus.Left => SolvingStatus.Left,
            _ => SolvingStatus.Closed
        };
    }
}
