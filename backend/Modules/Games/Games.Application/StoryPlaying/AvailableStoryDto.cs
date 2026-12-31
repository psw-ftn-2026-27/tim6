namespace Games.Application.StoryPlaying;

// A story in the explorer's list, with how many of its episodes they solved.
public sealed record AvailableStoryDto(
    Guid Id,
    string Name,
    int EpisodeCount,
    int SolvedEpisodeCount,
    StoryPlayState State);
