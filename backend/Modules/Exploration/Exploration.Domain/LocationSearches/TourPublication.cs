using Exploration.Domain.Tours;

namespace Exploration.Domain.LocationSearches;

public sealed record TourPublication(DateTime PublishedAt, List<PublishedKeyPoint> KeyPoints);
