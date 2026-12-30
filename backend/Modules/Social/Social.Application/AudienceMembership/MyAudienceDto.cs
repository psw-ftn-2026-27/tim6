namespace Social.Application.AudienceMembership;

public sealed record MyAudienceDto(
    Guid AuthorId, string? AuthorEmail, Guid OriginTourId, string? OriginTourName, DateTime JoinedAt);
