using System.Net.Http.Json;
using FluentAssertions;
using Shared.Tests;
using Social.Application.CompanionRecommendations;
using Social.Domain.DismissedRecommendations;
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

        var response = await client.GetFromJsonAsync<CompanionRecommendationsDto>(
            "/api/social/companion-recommendations", JsonOptions);

        var recommendations = response!.Recommendations;
        recommendations.Should().ContainEquivalentOf(new CompanionRecommendationDto(
            FollowSeed.DemoExplorer, FollowSeed.DemoExplorerEmail, RecommendationSource.Clubs, [], [sharedClub.Name], null));
        recommendations.Select(recommendation => recommendation.UserId)
            .Should().NotContain([dismissedMember, followedMember]);
    }

    [Fact]
    public async Task Explorer_with_completed_tours_is_recommended_a_companion_by_shared_tags_with_the_newer_of_their_two_experiences()
    {
        var newerExperience = ExperienceSeed.SecondExplorersSalashesRatedAsVineyards;
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetFromJsonAsync<CompanionRecommendationsDto>(
            "/api/social/companion-recommendations", JsonOptions);

        response!.Recommendations.Should().ContainEquivalentOf(new CompanionRecommendationDto(
            WellKnownUsers.SecondExplorer, null, RecommendationSource.Tags, ["priroda", "vino"], [],
            new LatestExperienceDto(newerExperience.Id, newerExperience.TourName, newerExperience.Rating.Value)));
    }
}
