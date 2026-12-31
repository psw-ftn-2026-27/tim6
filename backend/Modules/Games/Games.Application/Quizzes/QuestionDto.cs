namespace Games.Application.Quizzes;

public sealed record QuestionDto(string Text, List<AnswerOptionDto> Options);
