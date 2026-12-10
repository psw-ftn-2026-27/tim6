namespace Social.Domain.Experiences;

/// <summary>
/// An experience as <see cref="ExperienceStatisticsCalculator"/> sees it: the tour it is about,
/// its rating, how many moments it holds, and when it was written.
/// </summary>
public sealed record RatedExperience(string TourName, int Rating, int MomentCount, DateTime CreatedAt);
