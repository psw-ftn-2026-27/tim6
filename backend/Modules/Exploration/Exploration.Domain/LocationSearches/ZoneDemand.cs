namespace Exploration.Domain.LocationSearches;

public sealed record ZoneDemand(DemandZone Zone, DemandSummary Summary, List<WeeklyDemand> Weeks);
