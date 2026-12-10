using Exploration.Domain.Tours;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed record DifficultyVoteDto(TourDifficulty Difficulty, int Count);
