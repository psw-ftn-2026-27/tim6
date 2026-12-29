namespace Social.Application.AudienceMembership;

public sealed record AudienceOfferDto(
    Guid AuthorId, string? AuthorEmail, Guid TourId, string TourName, DateTime TourCompletedAt);
