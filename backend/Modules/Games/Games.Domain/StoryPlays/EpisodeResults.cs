namespace Games.Domain.StoryPlays;

// How the explorers did on one episode of a story. An episode is highlighted when no other has more
// explorers who gave up on it, so several can be highlighted at once.
public sealed record EpisodeResults(
    int Number,
    int UnlockedCount,
    int SolvedCount,
    int AbandonedCount,
    bool IsHighlighted);
