namespace Exploration.Contracts;

public sealed record NearbyTour(Guid TourId, string Name, string Difficulty, double LengthInKilometers, List<NearbyTourKeyPoint> KeyPoints);
