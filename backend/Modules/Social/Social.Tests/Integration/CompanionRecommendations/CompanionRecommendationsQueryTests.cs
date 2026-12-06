using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.CompanionRecommendations;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.CompanionRecommendations;

public class CompanionRecommendationsQueryTests : BaseIntegrationTest
{
    public CompanionRecommendationsQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Recommendations_show_club_mates_with_their_email_and_shared_clubs_but_not_dismissed_or_followed_ones()
    {
        var sharedClub = ClubSeed.ClubWithTwoModeratorsAndDemoExplorerAsPlainMember;
        var dismissedMember = DismissedRecommendationSeed.AdministratorDismissedExplorer.DismissedUserId;
        var followedMember = FollowSeed.AdministratorFollowsSecondExplorer.FollowedUserId;
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var recommendations = await client.GetFromJsonAsync<List<CompanionRecommendationDto>>(
            "/api/social/companion-recommendations", JsonOptions);

        recommendations.Should().ContainEquivalentOf(new CompanionRecommendationDto(
            FollowSeed.DemoExplorer, FollowSeed.DemoExplorerEmail, [sharedClub.Name]));
        recommendations!.Select(recommendation => recommendation.UserId)
            .Should().NotContain([dismissedMember, followedMember]);
    }
}
