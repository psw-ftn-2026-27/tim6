using FluentAssertions;
using Social.Domain.Experiences;
using Xunit;

namespace Social.Tests.Unit.Experiences;

public class ExperienceStatisticsCalculatorTests
{
    private readonly DateTime _now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);
    private readonly ExperienceStatisticsCalculator _calculator = new();

    [Fact]
    public void Experiences_and_their_moments_are_counted()
    {
        var experiences = new List<RatedExperience>
        {
            Experience("Fruškogorski manastiri", rating: 4, momentCount: 3),
            Experience("Palićko jezero", rating: 2, momentCount: 0),
            Experience("Bački salaši", rating: 5, momentCount: 2)
        };

        var statistics = _calculator.Calculate(experiences);

        statistics.ExperienceCount.Should().Be(3);
        statistics.MomentCount.Should().Be(5);
    }

    [Fact]
    public void Average_rating_is_the_mean_of_all_ratings()
    {
        var experiences = new List<RatedExperience>
        {
            Experience("Fruškogorski manastiri", rating: 4),
            Experience("Palićko jezero", rating: 2),
            Experience("Bački salaši", rating: 5)
        };

        var statistics = _calculator.Calculate(experiences);

        statistics.AverageRating.Should().BeApproximately(11 / 3.0, 0.0001);
    }

    [Fact]
    public void Highest_rated_tour_is_the_tour_of_the_best_rated_experience()
    {
        var experiences = new List<RatedExperience>
        {
            Experience("Fruškogorski manastiri", rating: 4),
            Experience("Bački salaši", rating: 5),
            Experience("Palićko jezero", rating: 2)
        };

        var statistics = _calculator.Calculate(experiences);

        statistics.HighestRatedTourName.Should().Be("Bački salaši");
    }

    [Fact]
    public void Among_equally_rated_experiences_the_newest_one_gives_the_highest_rated_tour()
    {
        var experiences = new List<RatedExperience>
        {
            Experience("Fruškogorski manastiri", rating: 5, createdAt: _now.AddDays(-2)),
            Experience("Bački salaši", rating: 5, createdAt: _now),
            Experience("Palićko jezero", rating: 5, createdAt: _now.AddDays(-1))
        };

        var statistics = _calculator.Calculate(experiences);

        statistics.HighestRatedTourName.Should().Be("Bački salaši");
    }

    [Fact]
    public void Rating_distribution_lists_every_rating_from_one_to_five_with_its_count()
    {
        var experiences = new List<RatedExperience>
        {
            Experience("Fruškogorski manastiri", rating: 5),
            Experience("Bački salaši", rating: 5),
            Experience("Palićko jezero", rating: 2)
        };

        var statistics = _calculator.Calculate(experiences);

        statistics.RatingDistribution.Should().Equal(
            new RatingCount(1, 0),
            new RatingCount(2, 1),
            new RatingCount(3, 0),
            new RatingCount(4, 0),
            new RatingCount(5, 2));
    }

    [Fact]
    public void Without_experiences_counts_are_zero_and_there_is_no_average_or_highest_rated_tour()
    {
        var statistics = _calculator.Calculate([]);

        statistics.ExperienceCount.Should().Be(0);
        statistics.MomentCount.Should().Be(0);
        statistics.AverageRating.Should().BeNull();
        statistics.HighestRatedTourName.Should().BeNull();
        statistics.RatingDistribution.Should().OnlyContain(count => count.ExperienceCount == 0)
            .And.HaveCount(Rating.Max - Rating.Min + 1);
    }

    private RatedExperience Experience(string tourName, int rating, int momentCount = 1, DateTime? createdAt = null)
    {
        return new RatedExperience(tourName, rating, momentCount, createdAt ?? _now);
    }
}
