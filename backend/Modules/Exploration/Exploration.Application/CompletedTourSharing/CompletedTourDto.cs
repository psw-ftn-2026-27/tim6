namespace Exploration.Application.CompletedTourSharing;

public sealed record CompletedTourDto(Guid TouristId, Guid TourId, string Name, List<string> Tags);
