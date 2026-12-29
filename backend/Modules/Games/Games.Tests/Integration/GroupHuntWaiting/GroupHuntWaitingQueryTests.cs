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
    public async Task Waiter_sees_how_many_are_counted_and_that_they_are_waiting()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var room = HuntWaitingRoomSeed.CityCenterWithWaitingSecondExplorerAndStaleWaiter;

        var waitingRoom = await client.GetFromJsonAsync<WaitingRoomDto>(
            $"/api/games/group-hunts/{room.HuntId}/waiting-room", JsonOptions);

        waitingRoom!.WaitingCount.Should().Be(room.CountWaiting(DateTime.UtcNow));
        waitingRoom.IsWaiting.Should().BeTrue();
    }

    [Fact]
    public async Task Waiting_room_of_a_group_hunt_nobody_joined_counts_nobody()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;

        var waitingRoom = await client.GetFromJsonAsync<WaitingRoomDto>(
            $"/api/games/group-hunts/{hunt.Id}/waiting-room", JsonOptions);

        waitingRoom!.WaitingCount.Should().Be(0);
        waitingRoom.IsWaiting.Should().BeFalse();
        waitingRoom.FormationDeadline.Should().BeNull();
    }

    [Fact]
    public async Task Waiting_room_of_a_draft_is_not_found()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.GetAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/waiting-room");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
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
