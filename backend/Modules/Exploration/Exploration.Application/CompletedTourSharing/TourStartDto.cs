using Exploration.Domain.Tours;

namespace Exploration.Application.CompletedTourSharing;

public sealed record TourStartDto(
    Guid TourId,
    string Name,
    TourDifficulty Difficulty,
    double LengthInKilometers,
    double StartLatitude,
    double StartLongitude,
    List<PublicKeyPointDto> PublicKeyPoints);
