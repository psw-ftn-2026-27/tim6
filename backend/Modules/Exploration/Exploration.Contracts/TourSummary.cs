namespace Exploration.Contracts;

public sealed record TourSummary(Guid TourId, string Name, string Difficulty, double LengthInKilometers, double? Latitude, double? Longitude);
