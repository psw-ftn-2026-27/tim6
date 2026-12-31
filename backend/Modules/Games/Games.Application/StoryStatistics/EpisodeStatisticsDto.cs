namespace Games.Application.StoryStatistics;

public sealed record EpisodeStatisticsDto(
    int Number,
    string Title,
    int UnlockedCount,
    int SolvedCount,
    int AbandonedCount,
    bool IsHighlighted);
