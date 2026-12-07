using Exploration.Domain.Tours;

namespace Exploration.Domain.QuestionnaireAnswers;

public sealed record DifficultyVote(TourDifficulty Difficulty, int Count);
