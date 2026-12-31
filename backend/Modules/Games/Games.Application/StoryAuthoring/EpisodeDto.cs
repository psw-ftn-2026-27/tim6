using Games.Application.Challenges;
using Games.Application.Quizzes;

namespace Games.Application.StoryAuthoring;

// ReleaseDay counts from the first publishing; ReleaseMoment is null until then.
public sealed record EpisodeDto(
    Guid Id,
    int Number,
    string? Title,
    string? StoryPart,
    LocationDto? Location,
    QuestionDto? Question,
    int? Price,
    List<string> MissingParts,
    int ReleaseDay,
    DateTime? ReleaseMoment);
