using Social.Application.Trips;

namespace Social.Application.TripMembership;

public sealed record ReceivedTripInvitationDto(
    Guid TripId,
    Guid OwnerId,
    string? OwnerEmail,
    string? TripName,
    DestinationDto Destination,
    DateOnly StartDate,
    DateOnly EndDate);
