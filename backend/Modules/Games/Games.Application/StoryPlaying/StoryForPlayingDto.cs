using Games.Application.ExplorerExperiences;

namespace Games.Application.StoryPlaying;

// Episodes are ordered by their number. The final text and the XP award are there only for a
// finished story.
public sealed record StoryForPlayingDto(
    Guid Id,
    string Name,
    StoryPlayState State,
    List<EpisodeForPlayingDto> Episodes,
    string? FinalText,
    XpAwardDto? XpAward);
