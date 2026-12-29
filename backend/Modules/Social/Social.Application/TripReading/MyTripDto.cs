using Social.Application.Trips;

namespace Social.Application.TripReading;

public sealed record MyTripDto(
    Guid Id,
    string? Name,
    DestinationDto Destination,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsCreator);
