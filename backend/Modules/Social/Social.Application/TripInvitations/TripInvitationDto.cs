namespace Social.Application.TripInvitations;

public sealed record TripInvitationDto(Guid UserId, string? UserEmail, DateTime SentAt);
