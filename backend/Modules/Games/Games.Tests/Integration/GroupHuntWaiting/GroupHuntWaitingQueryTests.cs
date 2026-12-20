using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.GroupHuntWaiting;
using Games.Domain.GroupHunts;
using Games.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntWaiting;

public class GroupHuntWaitingQueryTests : BaseIntegrationTest
{
    public GroupHuntWaitingQueryTests(GamesApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Waiting_room_after_the_group_formed_shows_the_group_with_the_emails_of_its_members()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.IdentityDemoExplorer, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer;

        var waitingRoom = await client.GetFromJsonAsync<WaitingRoomDto>(
            $"/api/games/group-hunts/{run.HuntId}/waiting-room", JsonOptions);

        waitingRoom!.Hunt.MeetingAreaRadiusInMeters.Should().Be(GroupHunt.ActivationRadius);
        waitingRoom.FormedGroup!.Members.Should().Equal(
            new GroupMemberDto(GroupHuntRunSeed.IdentityDemoExplorer, GroupHuntRunSeed.IdentityDemoExplorerEmail),
            new GroupMemberDto(WellKnownUsers.Explorer, "Explorer"));
    }

    [Fact]
    public async Task Waiting_room_after_the_group_formed_leads_to_the_run_of_the_group()
    {
        var client = Factory.CreateClientFor(GroupHuntRunSeed.IdentityDemoExplorer, "explorer");
        var run = GroupHuntRunSeed.CityCenterGroupOfDemoExplorerAndExplorer;

        var waitingRoom = await client.GetFromJsonAsync<WaitingRoomDto>(
            $"/api/games/group-hunts/{run.HuntId}/waiting-room", JsonOptions);

        waitingRoom!.FormedGroup!.RunId.Should().Be(run.Id);
    }

    [Fact]
    public async Task Anonymous_user_cannot_open_a_waiting_room()
    {
        var client = Factory.CreateClient();

        var response = await client.GetAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/waiting-room");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_open_a_waiting_room()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.GetAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/waiting-room");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
