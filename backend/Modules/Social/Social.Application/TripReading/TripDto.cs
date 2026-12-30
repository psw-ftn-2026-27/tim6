using Social.Application.Trips;

namespace Social.Application.TripReading;

public sealed record TripDto(
    Guid Id,
    Guid OwnerId,
    string? Name,
    DestinationDto Destination,
    DateOnly StartDate,
    DateOnly EndDate,
    List<TripMemberDto> Members);
