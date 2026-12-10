using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.ExperienceAuthoring;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.ExperienceAuthoring;

public class ExperienceAuthoringQueryTests : BaseIntegrationTest
{
    public ExperienceAuthoringQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task My_experiences_are_only_the_explorers_own_newest_first()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedIds = ExperienceSeed.All
            .Where(experience => experience.AuthorId == WellKnownUsers.Explorer)
            .OrderByDescending(experience => experience.CreatedAt)
            .Select(experience => experience.Id);

        var experiences = await client.GetFromJsonAsync<List<MyExperienceDto>>("/api/social/experiences/mine", JsonOptions);

        experiences!.Select(experience => experience.Id).Should().Equal(expectedIds);
    }

    [Fact]
    public async Task Statistics_cover_only_the_explorers_own_experiences_with_all_five_ratings()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var own = ExperienceSeed.All
            .Where(experience => experience.AuthorId == WellKnownUsers.Explorer)
            .ToList();
        var expectedDistribution = Enumerable.Range(1, 5)
            .Select(rating => new RatingCountDto(rating, own.Count(experience => experience.Rating.Value == rating)));

        var statistics = await client.GetFromJsonAsync<MyExperienceStatisticsDto>("/api/social/experiences/mine/statistics", JsonOptions);

        statistics!.ExperienceCount.Should().Be(own.Count);
        statistics.MomentCount.Should().Be(own.Sum(experience => experience.Moments.Count));
        statistics.AverageRating.Should().Be(own.Average(experience => experience.Rating.Value));
        statistics.RatingDistribution.Should().Equal(expectedDistribution);
    }

    [Fact]
    public async Task Highest_rated_tour_comes_from_the_newer_experience_when_ratings_are_equal()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var expectedTourName = ExperienceSeed.All
            .Where(experience => experience.AuthorId == WellKnownUsers.SecondExplorer)
            .OrderByDescending(experience => experience.Rating.Value)
            .ThenByDescending(experience => experience.CreatedAt)
            .First()
            .TourName;

        var statistics = await client.GetFromJsonAsync<MyExperienceStatisticsDto>("/api/social/experiences/mine/statistics", JsonOptions);

        statistics!.HighestRatedTourName.Should().Be(expectedTourName);
    }

    [Fact]
    public async Task Explorer_without_experiences_sees_zeros_without_average_or_highest_rated_tour()
    {
        var client = Factory.CreateClientFor(Guid.NewGuid(), "explorer");

        var statistics = await client.GetFromJsonAsync<MyExperienceStatisticsDto>("/api/social/experiences/mine/statistics", JsonOptions);

        statistics!.ExperienceCount.Should().Be(0);
        statistics.MomentCount.Should().Be(0);
        statistics.AverageRating.Should().BeNull();
        statistics.HighestRatedTourName.Should().BeNull();
        statistics.RatingDistribution.Should().Equal(Enumerable.Range(1, 5).Select(rating => new RatingCountDto(rating, 0)));
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_experience_statistics()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/social/experiences/mine/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_experience_statistics()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/social/experiences/mine/statistics");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
