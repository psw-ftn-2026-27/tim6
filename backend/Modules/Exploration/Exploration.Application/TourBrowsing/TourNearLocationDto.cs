using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.TourBrowsing;

public sealed record TourNearLocationDto(
    Guid Id,
    string Name,
    TourDifficulty Difficulty,
    List<string> Tags,
    int? Price,
    double DistanceInMeters,
    LocationDto NearestKeyPoint);
