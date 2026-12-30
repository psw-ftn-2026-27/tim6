using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.AudienceAnalytics;
using Social.Domain.Audiences;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.AudienceAnalytics;

public class AudienceAnalyticsQueryTests : BaseIntegrationTest
{
    public AudienceAnalyticsQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_sees_their_active_members_with_email_circle_and_completed_tours_and_the_analytics()
    {
        var returning = AudienceMembershipSeed.ExplorerInSecondExplorersAudience;
        var oneTour = AudienceMembershipSeed.SecondDemoExplorerInSecondExplorersAudience;
        var averageRating = new[] { ExperienceSeed.ExplorersSalashes, ExperienceSeed.ExplorersVineyardsWithMoments }
            .Average(experience => experience.Rating.Value);
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var overview = (await client.GetFromJsonAsync<AudienceOverviewDto>("/api/social/audiences/overview", JsonOptions))!;

        overview.MemberCount.Should().Be(overview.Members.Count);
        overview.ReturningCount.Should().Be(1);
        overview.OneTourCount.Should().Be(1);
        overview.NewInLast30DaysCount.Should().Be(overview.Members.Count);
        overview.AverageRating.Should().Be(averageRating);
        overview.TopOriginTours.Should().BeEquivalentTo([
            new AudienceTourDto(TourSeed.PublishedMonasteries.Id, TourSeed.PublishedMonasteries.Name),
            new AudienceTourDto(TourSeed.PublishedForestTrail.Id, TourSeed.PublishedForestTrail.Name)]);
        overview.Members.Select(member => member.TouristId)
            .Should().BeEquivalentTo([returning.TouristId, oneTour.TouristId]);
        var returningMember = overview.Members.Single(member => member.TouristId == returning.TouristId);
        returningMember.Circle.Should().Be(AudienceCircle.Returning);
        returningMember.CompletedTours.Select(tour => tour.TourId).Should().BeEquivalentTo([
            TourSeed.PublishedMonasteries.Id, TourSeed.PublishedVineyards.Id,
            TourSeed.PublishedSalashes.Id, TourSeed.PublishedPalic.Id]);
        var oneTourMember = overview.Members.Single(member => member.TouristId == oneTour.TouristId);
        oneTourMember.Email.Should().Be(FollowSeed.SecondDemoExplorerEmail);
        oneTourMember.JoinedAt.Should().BeCloseTo(oneTour.JoinedAt, TimeSpan.FromMilliseconds(1));
        oneTourMember.Circle.Should().Be(AudienceCircle.OneTour);
        oneTourMember.CompletedTours.Should().Equal(
            new AudienceTourDto(TourSeed.PublishedForestTrail.Id, TourSeed.PublishedForestTrail.Name));
    }

    [Fact]
    public async Task Author_does_not_see_members_of_another_authors_audience()
    {
        var own = AudienceMembershipSeed.ThirdDemoExplorerInSecondDemoExplorersAudience;
        var client = Factory.CreateClientFor(own.AuthorId, "explorer");

        var overview = (await client.GetFromJsonAsync<AudienceOverviewDto>("/api/social/audiences/overview", JsonOptions))!;

        overview.Members.Select(member => member.TouristId).Should().Equal(own.TouristId);
    }

    [Fact]
    public async Task Anonymous_user_cannot_see_an_audience_overview()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync("/api/social/audiences/overview");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_see_an_audience_overview()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync("/api/social/audiences/overview");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
