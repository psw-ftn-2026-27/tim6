using System.Net.Http.Json;
using FluentAssertions;
using Social.Application.AudienceMembership;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.AudienceMembership;

public class AudienceMembershipQueryTests : BaseIntegrationTest
{
    public AudienceMembershipQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_sees_one_offer_per_author_from_the_latest_completion_newest_first_with_email_and_tour_name()
    {
        var latestOfDemoExplorer = TourExecutionSeed.ThirdDemoExplorersCompletedStreetArt;
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");

        var offers = (await client.GetFromJsonAsync<List<AudienceOfferDto>>("/api/social/audiences/offers", JsonOptions))!;

        offers.Select(offer => (offer.AuthorId, offer.AuthorEmail, offer.TourId, offer.TourName)).Should().Equal(
            (FollowSeed.ThirdExplorer, (string?)null, TourSeed.PublishedNightSky.Id, TourSeed.PublishedNightSky.Name),
            (FollowSeed.DemoExplorer, FollowSeed.DemoExplorerEmail, TourSeed.PublishedStreetArt.Id, TourSeed.PublishedStreetArt.Name));
        offers.Single(offer => offer.AuthorId == FollowSeed.DemoExplorer).TourCompletedAt
            .Should().BeCloseTo(latestOfDemoExplorer.EndedAt!.Value, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Tourist_sees_only_their_active_memberships_with_the_tour_and_date_of_joining()
    {
        var joined = AudienceMembershipSeed.ThirdDemoExplorerInSecondDemoExplorersAudience;
        var expectedAuthorIds = AudienceMembershipSeed.All
            .Where(membership => membership.TouristId == joined.TouristId && membership.LeftAt is null)
            .Select(membership => membership.AuthorId);
        var client = Factory.CreateClientFor(joined.TouristId, "explorer");

        var audiences = (await client.GetFromJsonAsync<List<MyAudienceDto>>("/api/social/audiences/mine", JsonOptions))!;

        audiences.Select(audience => audience.AuthorId).Should().BeEquivalentTo(expectedAuthorIds);
        var audience = audiences.Single(audience => audience.AuthorId == joined.AuthorId);
        audience.AuthorEmail.Should().Be(FollowSeed.SecondDemoExplorerEmail);
        audience.OriginTourId.Should().Be(joined.OriginTourId);
        audience.OriginTourName.Should().Be(TourSeed.PublishedRiverIslands.Name);
        audience.JoinedAt.Should().BeCloseTo(joined.JoinedAt, TimeSpan.FromMilliseconds(1));
    }
}
