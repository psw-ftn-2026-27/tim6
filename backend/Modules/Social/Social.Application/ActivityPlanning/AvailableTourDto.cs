namespace Social.Application.ActivityPlanning;

public sealed record AvailableTourDto(
    Guid TourId,
    string Name,
    string Difficulty,
    double LengthInKilometers,
    List<AvailableTourKeyPointDto> KeyPoints,
    bool IsProposed);
