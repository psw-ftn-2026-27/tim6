using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public sealed record SearchMoment(Location Center, DateTime SearchedAt);
