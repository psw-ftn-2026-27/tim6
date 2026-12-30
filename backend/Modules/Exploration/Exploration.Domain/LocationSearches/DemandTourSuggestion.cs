using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public sealed record DemandTourSuggestion(TourDifficulty? Difficulty, List<string> Tags);
