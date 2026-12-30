namespace Exploration.Application.DemandInsight;

public sealed record ZoneDemandDto(DemandZoneDto Zone, DemandSummaryDto Summary, List<WeeklyDemandDto> Weeks);
