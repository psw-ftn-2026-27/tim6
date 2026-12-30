using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.AudienceMembership;

public class AudienceMembershipCommandTests : BaseIntegrationTest
{
    private static readonly Guid Tourist = FollowSeed.ThirdDemoExplorer;
    private static readonly Guid OfferingAuthor = FollowSeed.DemoExplorer;

    public AudienceMembershipCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Tourist_joins_the_audience_of_an_author_whose_tour_they_completed()
    {
        var client = Factory.CreateClientFor(Tourist, "explorer");

        var response = await client.PostAsync($"/api/social/audiences/{OfferingAuthor}/join", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.AudienceMemberships.Single(membership =>
            membership.TouristId == Tourist && membership.AuthorId == OfferingAuthor);
        stored.OriginTourId.Should().Be(TourSeed.PublishedStreetArt.Id);
        stored.LeftAt.Should().BeNull();
    }

    [Fact]
    public async Task Joining_without_an_open_offer_stores_no_membership()
    {
        var joined = AudienceMembershipSeed.ThirdDemoExplorerInSecondDemoExplorersAudience;
        var before = CountMemberships(joined.TouristId, joined.AuthorId);
        var client = Factory.CreateClientFor(joined.TouristId, "explorer");

        var response = await client.PostAsync($"/api/social/audiences/{joined.AuthorId}/join", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        CountMemberships(joined.TouristId, joined.AuthorId).Should().Be(before);
    }

    [Fact]
    public async Task Tourist_declines_an_offer_and_the_completion_it_came_from_is_remembered()
    {
        var completedAt = TourExecutionSeed.ThirdDemoExplorersCompletedStreetArt.EndedAt!.Value;
        var client = Factory.CreateClientFor(Tourist, "explorer");

        var response = await client.PostAsync($"/api/social/audiences/{OfferingAuthor}/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.DeclinedAudienceOffers.Single(declined =>
            declined.TouristId == Tourist && declined.AuthorId == OfferingAuthor);
        stored.TourCompletedAt.Should().BeCloseTo(completedAt, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Declining_without_an_open_offer_stores_no_declined_offer()
    {
        var alreadyDeclined = DeclinedAudienceOfferSeed.ThirdDemoExplorerDeclinedSecondExplorer;
        var before = CountDeclinedOffers(alreadyDeclined.TouristId, alreadyDeclined.AuthorId);
        var client = Factory.CreateClientFor(alreadyDeclined.TouristId, "explorer");

        var response = await client.PostAsync($"/api/social/audiences/{alreadyDeclined.AuthorId}/decline", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        CountDeclinedOffers(alreadyDeclined.TouristId, alreadyDeclined.AuthorId).Should().Be(before);
    }

    [Fact]
    public async Task Member_leaves_an_audience_and_the_time_of_leaving_is_stored()
    {
        var joined = AudienceMembershipSeed.ThirdDemoExplorerInSecondDemoExplorersAudience;
        var client = Factory.CreateClientFor(joined.TouristId, "explorer");

        var response = await client.PostAsync($"/api/social/audiences/{joined.AuthorId}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<SocialDbContext>();
        context.AudienceMemberships.Single(membership => membership.Id == joined.Id).LeftAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Leaving_an_audience_the_tourist_does_not_belong_to_changes_no_membership()
    {
        var before = ReadLeavingTimes();
        var client = Factory.CreateClientFor(Tourist, "explorer");

        var response = await client.PostAsync($"/api/social/audiences/{OfferingAuthor}/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        ReadLeavingTimes().Should().BeEquivalentTo(before);
    }

    [Theory]
    [InlineData("join")]
    [InlineData("decline")]
    [InlineData("leave")]
    public async Task Anonymous_user_cannot_manage_an_audience_membership(string command)
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/social/audiences/{OfferingAuthor}/{command}", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("join")]
    [InlineData("decline")]
    [InlineData("leave")]
    public async Task Administrator_cannot_manage_an_audience_membership(string command)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/social/audiences/{OfferingAuthor}/{command}", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private int CountMemberships(Guid touristId, Guid authorId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.AudienceMemberships.Count(membership =>
            membership.TouristId == touristId && membership.AuthorId == authorId);
    }

    private int CountDeclinedOffers(Guid touristId, Guid authorId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.DeclinedAudienceOffers.Count(declined =>
            declined.TouristId == touristId && declined.AuthorId == authorId);
    }

    private Dictionary<Guid, DateTime?> ReadLeavingTimes()
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.AudienceMemberships.ToDictionary(membership => membership.Id, membership => membership.LeftAt);
    }
}
