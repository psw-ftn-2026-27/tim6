using Social.Application.Trips;

namespace Social.Application.TripAuthoring;

public sealed record CreateTripDto(
    string? Name,
    DestinationDto Destination,
    DateOnly StartDate,
    DateOnly EndDate,
    List<Guid>? InviteeIds = null);
