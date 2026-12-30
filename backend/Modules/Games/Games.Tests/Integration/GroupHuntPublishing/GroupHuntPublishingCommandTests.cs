using System.Net;
using FluentAssertions;
using Games.Domain.Challenges;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration.GroupHuntPublishing;

public class GroupHuntPublishingCommandTests : BaseIntegrationTest
{
    public GroupHuntPublishingCommandTests(GamesApiFactory factory) : base(factory) { }

    private ChallengeStatus ReadStatus(Guid huntId)
    {
        using var context = Factory.CreateContext<GamesDbContext>();
        return context.GroupHunts.Single(hunt => hunt.Id == huntId).Status;
    }

    [Fact]
    public async Task Administrator_publishes_a_complete_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadStatus(GroupHuntSeed.CompleteDraftFortress.Id).Should().Be(ChallengeStatus.Published);
    }

    [Fact]
    public async Task Incomplete_draft_cannot_be_published_and_stays_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.DraftWithTwoStationsRiverside.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStatus(GroupHuntSeed.DraftWithTwoStationsRiverside.Id).Should().Be(ChallengeStatus.Draft);
    }

    [Fact]
    public async Task Unknown_group_hunt_cannot_be_published()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/group-hunts/{huntId}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Any(hunt => hunt.Id == huntId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_publish_a_group_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_publish_a_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/publish", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_retires_a_published_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadStatus(GroupHuntSeed.PublishedCityCenter.Id).Should().Be(ChallengeStatus.Retired);
    }

    [Fact]
    public async Task Retiring_a_group_hunt_closes_its_waiting_room_at_once()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var room = HuntWaitingRoomSeed.BridgeWithTwoWaitersPastDeadline;

        var response = await client.PostAsync($"/api/games/group-hunts/{room.HuntId}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<GamesDbContext>();
        var stored = context.HuntWaitingRooms.AsNoTracking().Single(candidate => candidate.Id == room.Id);
        stored.Waiters.Should().BeEmpty();
        stored.FormationDeadline.Should().BeNull();
    }

    [Fact]
    public async Task Draft_cannot_be_retired_and_stays_a_draft()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.CompleteDraftFortress.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStatus(GroupHuntSeed.CompleteDraftFortress.Id).Should().Be(ChallengeStatus.Draft);
    }

    [Fact]
    public async Task Unknown_group_hunt_cannot_be_retired()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/group-hunts/{huntId}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Any(hunt => hunt.Id == huntId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_retire_a_group_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_retire_a_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/retire", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Administrator_archives_a_retired_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.RetiredParks.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        ReadStatus(GroupHuntSeed.RetiredParks.Id).Should().Be(ChallengeStatus.Archived);
    }

    [Fact]
    public async Task Published_group_hunt_cannot_be_archived_and_stays_published()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.PublishedCityCenter.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        ReadStatus(GroupHuntSeed.PublishedCityCenter.Id).Should().Be(ChallengeStatus.Published);
    }

    [Fact]
    public async Task Unknown_group_hunt_cannot_be_archived()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");
        var huntId = Guid.NewGuid();

        var response = await client.PostAsync($"/api/games/group-hunts/{huntId}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHunts.Any(hunt => hunt.Id == huntId).Should().BeFalse();
    }

    [Fact]
    public async Task Anonymous_user_cannot_archive_a_group_hunt()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.RetiredParks.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Explorer_cannot_archive_a_group_hunt()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/games/group-hunts/{GroupHuntSeed.RetiredParks.Id}/archive", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
