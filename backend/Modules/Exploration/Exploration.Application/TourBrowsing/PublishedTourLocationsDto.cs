using Exploration.Application.Tours;
using Exploration.Domain.Tours;

namespace Exploration.Application.TourBrowsing;

public sealed record PublishedTourLocationsDto(
    Guid Id,
    string Name,
    TourDifficulty Difficulty,
    List<string> Tags,
    List<LocationDto> KeyPointLocations);
