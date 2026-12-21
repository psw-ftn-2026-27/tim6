using Social.Application.Experiences;

namespace Social.Application.ExperienceReading;

public sealed record ExperienceDto(
    Guid Id,
    Guid TourId,
    string TourName,
    string Story,
    int Rating,
    List<ExperienceMomentDto> Moments,
    DateTime CreatedAt);
