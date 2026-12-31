using Games.Application.Challenges;
using Games.Application.Quizzes;

namespace Games.Application.StoryPlaying;

// Price is null for the first episode, which is free. A locked episode has nothing after its state
// (P8); its ID is there only so that it can be unlocked. MetersToGo is set only for an unlocked episode
// when the position is known, and Question only when it is zero (P9).
public sealed record EpisodeForPlayingDto(
    Guid Id,
    int Number,
    string Title,
    int? Price,
    DateTime ReleaseMoment,
    EpisodePlayState State,
    string? StoryPart,
    LocationDto? Location,
    double? MetersToGo,
    QuestionForSolvingDto? Question);
