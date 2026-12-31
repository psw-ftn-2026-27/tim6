using Games.Application.Challenges;

namespace Games.Application.StoryPlaying;

// OptionIndex is the position of the picked answer option in the question.
public sealed record SolveEpisodeDto(LocationDto Position, int OptionIndex);
