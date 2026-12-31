namespace Games.Application.StoryStatistics;

// Only totals, so nothing about a single explorer can be sent (P5). The percentage is null while nobody
// has started the story, and the average duration while nobody has finished it.
public sealed record StoryStatisticsDto(
    string StoryName,
    int StartedCount,
    int FinishedCount,
    double? FinishedPercentage,
    int SpentCoins,
    TimeSpan? AverageDuration,
    List<EpisodeStatisticsDto> Episodes);
