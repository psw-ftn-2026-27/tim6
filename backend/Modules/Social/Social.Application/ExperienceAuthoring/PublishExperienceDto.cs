using Social.Application.Experiences;

namespace Social.Application.ExperienceAuthoring;

public sealed record PublishExperienceDto(Guid TourId, string Story, int Rating, List<ExperienceMomentDto> Moments);
