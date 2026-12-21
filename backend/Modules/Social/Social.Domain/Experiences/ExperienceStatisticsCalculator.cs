namespace Social.Domain.Experiences;

public sealed class ExperienceStatisticsCalculator
{
    public ExperienceStatistics Calculate(List<RatedExperience> experiences)
    {
        return new ExperienceStatistics(
            experiences.Count,
            experiences.Sum(experience => experience.MomentCount),
            experiences.Count == 0 ? null : experiences.Average(experience => experience.Rating),
            HighestRatedTourName(experiences),
            RatingDistribution(experiences));
    }

    private static string? HighestRatedTourName(List<RatedExperience> experiences)
    {
        return experiences
            .OrderByDescending(experience => experience.Rating)
            .ThenByDescending(experience => experience.CreatedAt)
            .FirstOrDefault()?
            .TourName;
    }

    private static List<RatingCount> RatingDistribution(List<RatedExperience> experiences)
    {
        return Enumerable.Range(Rating.Min, Rating.Max - Rating.Min + 1)
            .Select(rating => new RatingCount(rating, experiences.Count(experience => experience.Rating == rating)))
            .ToList();
    }
}
