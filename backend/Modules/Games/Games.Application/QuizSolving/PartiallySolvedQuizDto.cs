namespace Games.Application.QuizSolving;

// A quiz the explorer submitted but has not solved: EarnedXp is what they earned on it so far,
// out of the quiz's QuizXp.
public sealed record PartiallySolvedQuizDto(Guid Id, string Name, int EarnedXp, int QuizXp);
