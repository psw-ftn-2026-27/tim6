using Exploration.Domain.Tours;

namespace Exploration.Domain.QuestionnaireAnswers;

public sealed record TourSuggestion(TourDifficulty Difficulty, List<string> Tags, Location Center);
