namespace Games.Domain.StoryPlays;

// How all explorers together did on one story, with its episodes in order. The percentage is empty
// while nobody has started the story, and the average duration while nobody has finished it.
public sealed record StoryResults(
    int StartedCount,
    int FinishedCount,
    double? FinishedPercentage,
    int SpentCoins,
    TimeSpan? AverageDuration,
    IReadOnlyList<EpisodeResults> Episodes);
