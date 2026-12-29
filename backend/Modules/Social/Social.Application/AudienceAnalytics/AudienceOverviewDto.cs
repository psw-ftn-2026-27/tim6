namespace Social.Application.AudienceAnalytics;

public sealed record AudienceOverviewDto(
    int MemberCount,
    int ReturningCount,
    int OneTourCount,
    int NewInLast30DaysCount,
    List<AudienceTourDto> TopOriginTours,
    double? AverageRating,
    List<AudienceMemberDto> Members);
