using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.Stories;
using Shared.Domain.Exceptions;

namespace Games.Domain.StoryPlays;

// Playing a story needs the story, the explorer's play and their coins or XP together, so the rules
// that span those aggregates live here. Only the start looks at the status of the story, so a story
// that was started can be finished after it is retired or archived (P11).
public sealed class StoryProgression
{
    private const double SolvingRadiusInMeters = 50;

    public StoryPlay Start(Story story, StoryPlay? existingPlay, Guid explorerId, DateTime now)
    {
        if (story.Status != ChallengeStatus.Published)
        {
            throw new DomainException("This story is not available.");
        }
        if (existingPlay is not null)
        {
            throw new DomainException("You have already started this story.");
        }

        return new StoryPlay(story.Id, explorerId, story.Episodes[0].Id, now);
    }

    // Everything is checked before the coins are spent, so a rejection changes nothing (P3, P4). The
    // release counts from the first publishing and not from the start of the play (P5).
    public void Unlock(Story story, StoryPlay play, CoinAccount account, Guid episodeId, DateTime now)
    {
        var episode = story.GetEpisode(episodeId);
        play.EnsureCanUnlock(episodeId);
        if (episode.Number != play.Episodes.Count + 1)
        {
            throw new DomainException("Episodes are unlocked in order.");
        }
        if (story.ReleaseMoment(episodeId) > now)
        {
            throw new DomainException("This episode is not released yet.");
        }

        // Only the first episode has no price, and it is unlocked from the start.
        account.Spend(episode.Content.Price!.Value,
            new CoinReason(CoinReasonKind.UnlockedEpisode, $"{story.Name}: {episode.Content.Title}"), now);
        play.UnlockEpisode(episodeId, now);
    }

    // The answer is the position of the picked option. A wrong one changes nothing, so the explorer can
    // try again at once (P7). The last episode finishes the story and brings its XP without coins (P10).
    public void Solve(Story story, StoryPlay play, ExplorerExperience experience, Guid episodeId, Location position,
        int answer, DateTime now)
    {
        play.EnsureCanSolve(episodeId);
        var episode = story.GetEpisode(episodeId);
        if (MetersToGo(episode, position) > 0)
        {
            throw new DomainException($"An episode can be solved only within {SolvingRadiusInMeters} m of its place.");
        }
        if (!episode.Content.Question!.IsCorrectOption(answer))
        {
            throw new DomainException("That answer is not correct.");
        }

        play.SolveEpisode(episodeId, now);
        if (episode.Number == story.Episodes.Count)
        {
            play.Finish(experience.AwardWithoutCoins(story.Xp), now);
        }
    }

    // How many meters the explorer still has to come closer; zero means they are close enough (P6, P9).
    // A published story has a location in every episode.
    public double MetersToGo(Episode episode, Location position)
    {
        return Math.Max(0, episode.Content.Location!.DistanceTo(position) - SolvingRadiusInMeters);
    }
}
