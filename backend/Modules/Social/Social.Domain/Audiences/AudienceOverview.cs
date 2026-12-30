namespace Social.Domain.Audiences;

/// <summary>
/// What an author sees about their audience. It is calculated by <see cref="AudienceAnalyzer"/> and never stored.
/// </summary>
public sealed record AudienceOverview(
    int MemberCount,
    int ReturningCount,
    int OneTourCount,
    int NewInLast30DaysCount,
    List<Guid> TopOriginTourIds,
    double? AverageRating,
    List<AudienceMember> Members);
