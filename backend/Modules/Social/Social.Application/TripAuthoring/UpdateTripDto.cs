namespace Social.Application.TripAuthoring;

public sealed record UpdateTripDto(string? Name, DateOnly StartDate, DateOnly EndDate);
