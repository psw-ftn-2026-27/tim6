using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Tests;
using Social.Contracts;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.FollowStatusSharing;

public sealed class FollowStatusSharingQueryTests : BaseIntegrationTest
{
    public FollowStatusSharingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Each_other_user_gets_the_users_follow_state_toward_them()
    {
        using var scope = Factory.Services.CreateScope();
        var socialApi = scope.ServiceProvider.GetRequiredService<ISocialApi>();

        var states = await socialApi.GetFollowStatusesAsync(
            WellKnownUsers.SecondExplorer,
            [WellKnownUsers.Administrator, WellKnownUsers.Explorer, FollowSeed.ThirdExplorer]);

        states.Should().BeEquivalentTo(new Dictionary<Guid, FollowState>
        {
            [WellKnownUsers.Administrator] = FollowState.Following,
            [WellKnownUsers.Explorer] = FollowState.RequestSent,
            [FollowSeed.ThirdExplorer] = FollowState.NotFollowing
        });
    }

    [Fact]
    public async Task Unknown_and_repeated_users_get_one_not_following_entry_each()
    {
        var unknownUser = Guid.NewGuid();
        using var scope = Factory.Services.CreateScope();
        var socialApi = scope.ServiceProvider.GetRequiredService<ISocialApi>();

        var states = await socialApi.GetFollowStatusesAsync(
            WellKnownUsers.SecondExplorer, [unknownUser, unknownUser]);

        states.Should().BeEquivalentTo(new Dictionary<Guid, FollowState>
        {
            [unknownUser] = FollowState.NotFollowing
        });
    }
}
