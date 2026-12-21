using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.QuestionnaireAuthoring;

public sealed record TourSuggestionDto(TourDifficulty Difficulty, List<string> Tags, LocationDto Center);
