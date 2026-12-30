using Exploration.Domain.Tours;

namespace Exploration.Application.CompletedTourSharing;

public sealed record TourBasicsDto(
    Guid TourId,
    string Name,
    TourDifficulty Difficulty,
    double LengthInKilometers,
    PublicKeyPointDto? FirstPublicKeyPoint);
