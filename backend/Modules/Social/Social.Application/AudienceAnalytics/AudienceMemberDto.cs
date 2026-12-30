using Social.Domain.Audiences;

namespace Social.Application.AudienceAnalytics;

public sealed record AudienceMemberDto(
    Guid TouristId, string? Email, DateTime JoinedAt, AudienceCircle Circle, List<AudienceTourDto> CompletedTours);
