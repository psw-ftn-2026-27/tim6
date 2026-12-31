using Exploration.Domain.Tours;

namespace Exploration.Application.DemandInsight;

public sealed record DemandTourSuggestionDto(TourDifficulty? Difficulty, List<string> Tags);
