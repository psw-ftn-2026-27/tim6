using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.CompanionRecommendations;

public class CompanionRecommendationsCommandTests : BaseIntegrationTest
{
    private static readonly Guid Administrator = WellKnownUsers.Administrator;

    public CompanionRecommendationsCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task An_unauthenticated_user_cannot_dismiss_a_recommendation()
    {
        var client = Factory.CreateClient();

        var response = await DismissAsync(client, FollowSeed.DemoExplorer);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Dismissing_a_recommendation_remembers_the_dismissal()
    {
        var before = CountDismissals(Administrator, FollowSeed.DemoExplorer);
        var client = Factory.CreateClientFor(Administrator, "administrator");

        var response = await DismissAsync(client, FollowSeed.DemoExplorer);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        CountDismissals(Administrator, FollowSeed.DemoExplorer).Should().Be(before + 1);
    }

    [Fact]
    public async Task Dismissing_an_already_dismissed_person_again_succeeds_without_a_second_record()
    {
        var dismissed = DismissedRecommendationSeed.AdministratorDismissedExplorer;
        var before = CountDismissals(dismissed.DismisserId, dismissed.DismissedUserId);
        var client = Factory.CreateClientFor(dismissed.DismisserId, "administrator");

        var response = await DismissAsync(client, dismissed.DismissedUserId);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        CountDismissals(dismissed.DismisserId, dismissed.DismissedUserId).Should().Be(before);
    }

    private static Task<HttpResponseMessage> DismissAsync(HttpClient client, Guid dismissedUserId) =>
        client.PostAsync($"/api/social/companion-recommendations/{dismissedUserId}/dismiss", null);

    private int CountDismissals(Guid dismisserId, Guid dismissedUserId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.DismissedRecommendations.Count(dismissed =>
            dismissed.DismisserId == dismisserId && dismissed.DismissedUserId == dismissedUserId);
    }
}
