namespace Exploration.Application.DemandInsight;

public sealed record ZoneCoverageDto(DemandZoneDto Zone, DateTime FirstPublishedAt, int SearchCountBefore, int SearchCountAfter);
