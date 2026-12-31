namespace Exploration.Domain.LocationSearches;

public sealed record ZoneCoverage(DemandZone Zone, DateTime FirstPublishedAt, int SearchCountBefore, int SearchCountAfter);
