using Games.Application.Challenges;
using Games.Application.Quizzes;

namespace Games.Application.QuizAuthoring;

public sealed record UpdateQuizDto(string Name, string Instructions, int Xp, List<QuestionDto> Questions,
    LocationDto? Location, ThemeAndDurationDto ThemeAndDuration);
