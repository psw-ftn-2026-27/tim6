using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Games.Application.Challenges;
using Games.Application.GroupHuntWaiting;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Jobs;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntWaiting;

public class GroupHuntWaitingCommandTests : BaseIntegrationTest
{
    private static readonly LocationDto AtCityCenter = ToLocationDto(GroupHuntSeed.PublishedCityCenter);
    private static readonly LocationDto AtDanubePark = ToLocationDto(GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom);

    public GroupHuntWaitingCommandTests(GamesApiFactory factory) : base(factory) { }

    private static LocationDto ToLocationDto(GroupHunt hunt) =>
        new(hunt.Location!.Latitude, hunt.Location.Longitude);

    private HuntWaitingRoom? ReadRoom(Guid huntId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.HuntWaitingRooms.AsNoTracking().SingleOrDefault(room => room.HuntId == huntId);
    }

    [Fact]
    public async Task Explorer_at_the_meeting_point_joins_the_waiting_room_and_is_stored_in_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/join",
            AtDanubePark, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRoom(hunt.Id)!.Waiters.Select(waiter => waiter.TouristId).Should().Equal(WellKnownUsers.Explorer);
    }

    [Fact]
    public async Task Joining_from_outside_the_circle_around_the_meeting_point_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/join",
            new LocationDto(AtDanubePark.Latitude + 0.002, AtDanubePark.Longitude), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadRoom(hunt.Id).Should().BeNull();
    }

    [Fact]
    public async Task Joining_a_group_hunt_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var roomCountBefore = arrangeContext.HuntWaitingRooms.Count();

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{Guid.NewGuid()}/waiting-room/join",
            AtDanubePark, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.HuntWaitingRooms.Count().Should().Be(roomCountBefore);
    }

    [Fact]
    public async Task Joining_that_fills_the_group_stores_its_run_and_its_members_leave_the_waiting_room()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var hunt = GroupHuntSeed.PublishedCityCenter;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var runCountBefore = arrangeContext.GroupHuntRuns.Count();

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/join",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHuntRuns.Count().Should().Be(runCountBefore + 1);
        assertContext.GroupHuntRuns
            .Where(run => run.HuntId == hunt.Id)
            .OrderByDescending(run => run.FormedAt)
            .First().Members.Should().BeEquivalentTo([WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer]);
        ReadRoom(hunt.Id)!.Waiters.Select(waiter => waiter.TouristId)
            .Should().NotContain([WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer]);
    }

    [Fact]
    public async Task Anonymous_user_cannot_join_a_waiting_room()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom.Id}/waiting-room/join",
            AtDanubePark, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_join_a_waiting_room()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom.Id}/waiting-room/join",
            AtDanubePark, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Signal_of_a_waiter_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var hunt = GroupHuntSeed.PublishedCityCenter;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/signal",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRoom(hunt.Id)!.Waiters.Single(waiter => waiter.TouristId == WellKnownUsers.SecondExplorer)
            .LastSignalAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Fact]
    public async Task Signal_of_an_explorer_who_is_no_longer_counted_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(HuntWaitingRoomSeed.StaleWaiter, "explorer");
        var hunt = GroupHuntSeed.PublishedCityCenter;
        var seeded = HuntWaitingRoomSeed.CityCenterWithWaitingSecondExplorerAndStaleWaiter.Waiters
            .Single(waiter => waiter.TouristId == HuntWaitingRoomSeed.StaleWaiter);

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/signal",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadRoom(hunt.Id)!.Waiters.Single(waiter => waiter.TouristId == HuntWaitingRoomSeed.StaleWaiter)
            .LastSignalAt.Should().BeCloseTo(seeded.LastSignalAt, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Signal_for_a_retired_group_hunt_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(HuntWaitingRoomSeed.FirstWaiterOnRetiredHunt, "explorer");
        var hunt = GroupHuntSeed.RetiredRiverIslandForUpToThree;
        var seeded = HuntWaitingRoomSeed.RetiredRiverIslandWithTwoWaitersPastDeadline.Waiters
            .Single(waiter => waiter.TouristId == HuntWaitingRoomSeed.FirstWaiterOnRetiredHunt);

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/signal",
            ToLocationDto(hunt), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadRoom(hunt.Id)!.Waiters.Single(waiter => waiter.TouristId == HuntWaitingRoomSeed.FirstWaiterOnRetiredHunt)
            .LastSignalAt.Should().BeCloseTo(seeded.LastSignalAt, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Signal_for_a_group_hunt_that_does_not_exist_is_rejected_and_nothing_is_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var waiterCountBefore = arrangeContext.Set<Waiter>().Count();

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{Guid.NewGuid()}/waiting-room/signal",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Waiter>().Count().Should().Be(waiterCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_signal_in_a_waiting_room()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/waiting-room/signal",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_signal_in_a_waiting_room()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/waiting-room/signal",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Waiter_leaves_the_waiting_room_and_is_no_longer_in_it()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var hunt = GroupHuntSeed.PublishedCityCenter;

        var response = await client.PostAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRoom(hunt.Id)!.Waiters.Select(waiter => waiter.TouristId).Should().NotContain(WellKnownUsers.SecondExplorer);
    }

    [Fact]
    public async Task Leaving_a_group_hunt_that_does_not_exist_is_rejected_and_nothing_changes()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var waiterCountBefore = arrangeContext.Set<Waiter>().Count();

        var response = await client.PostAsync($"/api/games/group-hunts/{Guid.NewGuid()}/waiting-room/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<Waiter>().Count().Should().Be(waiterCountBefore);
    }

    [Fact]
    public async Task Anonymous_user_cannot_leave_a_waiting_room()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/waiting-room/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_leave_a_waiting_room()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync(
            $"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/waiting-room/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // The job row lives on the shared schema, which a Games test cannot seed, so the test calls the
    // handler through the interface the job runner calls.
    [Fact]
    public async Task Expired_deadline_with_enough_counted_waiters_stores_the_run_of_the_group()
    {
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>()
            .Single(candidate => candidate.JobName == WaitingRoomJobs.Deadline);
        var room = HuntWaitingRoomSeed.BridgeWithTwoWaitersPastDeadline;

        await handler.HandleAsync(room.HuntId, room.FormationDeadline!.Value);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<GroupHuntRun>().Where(run => run.HuntId == room.HuntId)
            .Should().ContainSingle().Which.Members.Should().BeEquivalentTo(
                [HuntWaitingRoomSeed.FirstWaiterPastDeadline, HuntWaitingRoomSeed.SecondWaiterPastDeadline]);
        ReadRoom(room.HuntId)!.Waiters.Should().BeEmpty();
    }

    [Fact]
    public async Task Expired_deadline_of_a_retired_group_hunt_stores_no_run_and_closes_the_waiting_room()
    {
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>()
            .Single(candidate => candidate.JobName == WaitingRoomJobs.Deadline);
        var room = HuntWaitingRoomSeed.RetiredRiverIslandWithTwoWaitersPastDeadline;

        await handler.HandleAsync(room.HuntId, room.FormationDeadline!.Value);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<GroupHuntRun>().Where(run => run.HuntId == room.HuntId).Should().BeEmpty();
        ReadRoom(room.HuntId)!.Waiters.Should().BeEmpty();
    }

    [Fact]
    public async Task Expired_deadline_of_a_group_hunt_nobody_joined_changes_nothing()
    {
        using var scope = Factory.Services.CreateScope();
        var handler = scope.ServiceProvider.GetServices<IJobHandler>()
            .Single(candidate => candidate.JobName == WaitingRoomJobs.Deadline);
        var hunt = GroupHuntSeed.PublishedDanubeParkWithoutWaitingRoom;
        using var arrangeContext = Factory.CreateContext<GamesDbContext>();
        var runCountBefore = arrangeContext.Set<GroupHuntRun>().Count(run => run.HuntId == hunt.Id);

        await handler.HandleAsync(hunt.Id, DateTime.UtcNow);

        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Set<GroupHuntRun>().Count(run => run.HuntId == hunt.Id).Should().Be(runCountBefore);
        ReadRoom(hunt.Id).Should().BeNull();
    }

    [Fact]
    public async Task Joining_that_counts_the_smallest_group_schedules_the_deadline_job_for_the_deadline_of_the_room()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var hunt = GroupHuntSeed.PublishedFortressGateForUpToFour;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/join",
            ToLocationDto(hunt), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var deadline = ReadRoom(hunt.Id)!.FormationDeadline;
        deadline.Should().NotBeNull();
        var job = Factory.Jobs.Scheduled.Should().ContainSingle().Subject;
        job.JobName.Should().Be(WaitingRoomJobs.Deadline);
        job.EntityId.Should().Be(hunt.Id);
        job.ScheduledFor.Should().BeCloseTo(deadline!.Value, TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Joining_that_fills_the_group_cancels_the_deadline_job()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var room = HuntWaitingRoomSeed.BridgeWithTwoWaitersPastDeadline;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{room.HuntId}/waiting-room/join",
            ToLocationDto(GroupHuntSeed.PublishedBridgeForUpToThree), JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        Factory.Jobs.Cancelled.Should().ContainSingle()
            .Which.Should().Be(new RecordedJob(WaitingRoomJobs.Deadline, room.HuntId, null));
    }

    [Fact]
    public async Task Leaving_below_the_smallest_group_cancels_the_deadline_and_its_job()
    {
        var client = Factory.CreateClientFor(HuntWaitingRoomSeed.FirstWaiterPastDeadline, "explorer");
        var room = HuntWaitingRoomSeed.BridgeWithTwoWaitersPastDeadline;

        var response = await client.PostAsync($"/api/games/group-hunts/{room.HuntId}/waiting-room/leave", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadRoom(room.HuntId)!.FormationDeadline.Should().BeNull();
        Factory.Jobs.Cancelled.Should().ContainSingle()
            .Which.Should().Be(new RecordedJob(WaitingRoomJobs.Deadline, room.HuntId, null));
    }

    [Fact]
    public async Task Every_member_of_a_group_formed_by_joining_is_notified()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var hunt = GroupHuntSeed.PublishedCityCenter;

        var response = await client.PostAsJsonAsync($"/api/games/group-hunts/{hunt.Id}/waiting-room/join",
            AtCityCenter, JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        Factory.Notifications.Sent.Should().OnlyContain(notification =>
            notification.Type == GroupFormationRecorder.GroupFormedNotificationType && notification.EntityId == hunt.Id);
        Factory.Notifications.Sent.Select(notification => notification.RecipientId)
            .Should().BeEquivalentTo([WellKnownUsers.Explorer, WellKnownUsers.SecondExplorer]);
    }
}
