using Games.Application.Challenges;
using Games.Application.Quizzes;

namespace Games.Application.StoryEpisodeAuthoring;

// An episode of a draft may lack any part, but a question that is given is a whole valid one.
public sealed record EpisodeContentDto(
    string? Title,
    string? StoryPart,
    LocationDto? Location,
    QuestionDto? Question,
    int? Price);
