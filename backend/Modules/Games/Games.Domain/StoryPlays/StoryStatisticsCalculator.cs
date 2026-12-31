using Games.Domain.Stories;

namespace Games.Domain.StoryPlays;

// The prices and the release moments belong to the story and the times to the plays, so what they
// say together is derived here. Expects a story that has been published and all of its plays.
public sealed class StoryStatisticsCalculator
{
    private static readonly TimeSpan AbandonedAfter = TimeSpan.FromDays(14);

    public StoryResults Calculate(Story story, IReadOnlyCollection<StoryPlay> plays, DateTime now)
    {
        var finished = plays.Where(play => play.FinishedAt is not null).ToList();
        var episodes = CalculateEpisodes(story, plays, now);

        return new StoryResults(
            plays.Count,
            finished.Count,
            plays.Count == 0 ? null : 100.0 * finished.Count / plays.Count,
            CalculateSpentCoins(story, episodes),
            CalculateAverageDuration(finished),
            episodes);
    }

    private static List<EpisodeResults> CalculateEpisodes(Story story, IReadOnlyCollection<StoryPlay> plays, DateTime now)
    {
        var abandoned = plays.Select(play => FindAbandonedEpisode(story, play, now)).OfType<Episode>().ToList();
        var abandonedCounts = story.Episodes.ToDictionary(
            episode => episode.Id,
            episode => abandoned.Count(other => other.Id == episode.Id));
        var highestCount = abandonedCounts.Values.Max();

        return story.Episodes
            .Select(episode => new EpisodeResults(
                episode.Number,
                plays.Count(play => FindEpisodePlay(play, episode) is not null),
                plays.Count(play => IsSolved(play, episode)),
                abandonedCounts[episode.Id],
                highestCount > 0 && abandonedCounts[episode.Id] == highestCount))
            .ToList();
    }

    // Every unlocked episode was paid for, except the first one, which is free (P2).
    private static int CalculateSpentCoins(Story story, List<EpisodeResults> results)
    {
        return story.Episodes.Zip(results, (episode, result) => (episode.Content.Price ?? 0) * result.UnlockedCount).Sum();
    }

    // A story is finished at the moment its last episode is solved (P3).
    private static TimeSpan? CalculateAverageDuration(List<StoryPlay> finished)
    {
        return finished.Count == 0
            ? null
            : TimeSpan.FromTicks((long)finished.Average(play => (play.FinishedAt!.Value - play.StartedAt).Ticks));
    }

    // The first episode the explorer has not solved, if they could have solved it for more than 14 days,
    // or null. It does not have to be unlocked, and later episodes are not counted.
    private static Episode? FindAbandonedEpisode(Story story, StoryPlay play, DateTime now)
    {
        var episode = story.Episodes.FirstOrDefault(episode => !IsSolved(play, episode));
        if (episode is null)
        {
            return null;
        }

        return now - AvailableSince(story, play, episode) > AbandonedAfter ? episode : null;
    }

    // The first episode is available from the start of the play. Every other one is available once it is
    // released and the previous one is solved, so waiting for a release is not giving up (P4).
    private static DateTime AvailableSince(Story story, StoryPlay play, Episode episode)
    {
        var previous = story.Episodes.SingleOrDefault(other => other.Number == episode.Number - 1);
        if (previous is null)
        {
            return play.StartedAt;
        }

        var releasedAt = story.ReleaseMoment(episode.Id)!.Value;
        var previousSolvedAt = FindEpisodePlay(play, previous)!.SolvedAt!.Value;
        return releasedAt > previousSolvedAt ? releasedAt : previousSolvedAt;
    }

    private static bool IsSolved(StoryPlay play, Episode episode)
    {
        return FindEpisodePlay(play, episode)?.SolvedAt is not null;
    }

    private static EpisodePlay? FindEpisodePlay(StoryPlay play, Episode episode)
    {
        return play.Episodes.SingleOrDefault(unlocked => unlocked.EpisodeId == episode.Id);
    }
}
