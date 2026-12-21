using System.Net;
using FluentAssertions;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.Following;

public class FollowingCommandTests : BaseIntegrationTest
{
    private static readonly Guid Administrator = WellKnownUsers.Administrator;
    private static readonly Guid Explorer = WellKnownUsers.Explorer;
    private static readonly Guid SecondExplorer = WellKnownUsers.SecondExplorer;
    private static readonly Guid ThirdExplorer = FollowSeed.ThirdExplorer;
    private static readonly Guid FourthExplorer = FollowSeed.FourthExplorer;
    private const string AnyId = "00000000-0000-0000-0000-000000000000";

    public FollowingCommandTests(SocialApiFactory factory) : base(factory) { }

    [Theory]
    [InlineData("POST", $"/api/social/follows/users/{AnyId}/requests")]
    [InlineData("DELETE", $"/api/social/follows/requests/{AnyId}")]
    [InlineData("DELETE", $"/api/social/follows/following/{AnyId}")]
    [InlineData("POST", $"/api/social/follows/requests/{AnyId}/accept")]
    [InlineData("POST", $"/api/social/follows/requests/{AnyId}/reject")]
    [InlineData("DELETE", $"/api/social/follows/followers/{AnyId}")]
    public async Task An_unauthenticated_user_cannot_change_follow_state(string method, string url)
    {
        var client = Factory.CreateClient();

        var response = await client.SendAsync(new HttpRequestMessage(new HttpMethod(method), url));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---- Sending requests ----

    [Fact]
    public async Task A_user_can_send_a_follow_request()
    {
        var response = await SendRequestAsync(ClientFor(Administrator), Explorer);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        HasRequest(Administrator, Explorer).Should().BeTrue();
        IsFollowing(Administrator, Explorer).Should().BeFalse();
    }

    [Fact]
    public async Task Sending_a_request_to_a_user_who_already_follows_the_sender_creates_only_the_follow()
    {
        var response = await SendRequestAsync(ClientFor(ThirdExplorer), Administrator);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        IsFollowing(ThirdExplorer, Administrator).Should().BeTrue();
        HasRequest(ThirdExplorer, Administrator).Should().BeFalse();
    }

    [Fact]
    public async Task Crossed_requests_both_wait_for_an_answer_instead_of_being_accepted_automatically()
    {
        var response = await SendRequestAsync(ClientFor(Explorer), SecondExplorer);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        HasRequest(Explorer, SecondExplorer).Should().BeTrue();
        HasRequest(SecondExplorer, Explorer).Should().BeTrue();
        IsFollowing(Explorer, SecondExplorer).Should().BeFalse();
        IsFollowing(SecondExplorer, Explorer).Should().BeFalse();
    }

    [Fact]
    public async Task A_second_request_is_rejected_while_one_is_still_pending()
    {
        var before = GetStoredState();

        var response = await SendRequestAsync(ClientFor(SecondExplorer), Explorer);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_user_cannot_send_a_request_to_a_user_they_already_follow()
    {
        var before = GetStoredState();

        var response = await SendRequestAsync(ClientFor(Administrator), ThirdExplorer);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_user_cannot_send_a_request_to_themselves()
    {
        var before = GetStoredState();

        var response = await SendRequestAsync(ClientFor(Administrator), Administrator);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    // ---- Cancelling requests ----

    [Fact]
    public async Task The_sender_can_cancel_a_pending_request()
    {
        var requestId = FollowRequestSeed.SecondExplorerPendingRequestToExplorer.Id;

        var response = await DeleteAsync(ClientFor(SecondExplorer), $"/api/social/follows/requests/{requestId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        GetStoredState().Requests.Should().NotContain(requestId);
    }

    [Fact]
    public async Task Cancelling_a_request_whose_follow_was_already_written_deletes_both_the_follow_and_the_request()
    {
        var requestId = FollowRequestSeed.FourthExplorerPendingRequestToAlreadyFollowedThirdExplorer.Id;

        var response = await DeleteAsync(ClientFor(FourthExplorer), $"/api/social/follows/requests/{requestId}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        RequestExists(requestId).Should().BeFalse();
        IsFollowing(FourthExplorer, ThirdExplorer).Should().BeFalse();
    }

    [Fact]
    public async Task Only_the_sender_can_cancel_a_request()
    {
        var before = GetStoredState();
        var requestId = FollowRequestSeed.SecondExplorerPendingRequestToExplorer.Id;

        var response = await DeleteAsync(ClientFor(Explorer), $"/api/social/follows/requests/{requestId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_request_that_does_not_exist_cannot_be_cancelled()
    {
        var before = GetStoredState();

        var response = await DeleteAsync(ClientFor(Administrator), $"/api/social/follows/requests/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    // ---- Unfollowing ----

    [Fact]
    public async Task A_user_can_unfollow_a_followed_user()
    {
        var requestsBefore = GetStoredState().Requests;

        var response = await DeleteAsync(ClientFor(Administrator), $"/api/social/follows/following/{SecondExplorer}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        IsFollowing(Administrator, SecondExplorer).Should().BeFalse();
        IsFollowing(SecondExplorer, Administrator).Should().BeTrue();
        GetStoredState().Requests.Should().BeEquivalentTo(requestsBefore);
    }

    [Fact]
    public async Task A_user_cannot_unfollow_a_user_they_have_no_relationship_with()
    {
        var before = GetStoredState();

        var response = await DeleteAsync(ClientFor(Administrator), $"/api/social/follows/following/{Explorer}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_user_cannot_unfollow_a_user_who_only_has_a_pending_request()
    {
        var before = GetStoredState();

        var response = await DeleteAsync(ClientFor(SecondExplorer), $"/api/social/follows/following/{Explorer}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    // ---- Accepting requests ----

    [Fact]
    public async Task Accepting_a_request_makes_the_sender_follow_and_deletes_the_request()
    {
        var requestId = FollowRequestSeed.SecondExplorerPendingRequestToExplorer.Id;

        var response = await PostAsync(ClientFor(Explorer), $"/api/social/follows/requests/{requestId}/accept");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        RequestExists(requestId).Should().BeFalse();
        IsFollowing(SecondExplorer, Explorer).Should().BeTrue();
        IsFollowing(Explorer, SecondExplorer).Should().BeFalse();
    }

    [Fact]
    public async Task Accepting_one_of_two_crossed_requests_makes_both_users_follow_and_deletes_both_requests()
    {
        var requestId = FollowRequestSeed.ThirdExplorerPendingRequestToExplorer.Id;
        var ownRequestId = FollowRequestSeed.ExplorerPendingRequestToThirdExplorer.Id;

        var response = await PostAsync(ClientFor(Explorer), $"/api/social/follows/requests/{requestId}/accept");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        RequestExists(requestId).Should().BeFalse();
        RequestExists(ownRequestId).Should().BeFalse();
        IsFollowing(ThirdExplorer, Explorer).Should().BeTrue();
        IsFollowing(Explorer, ThirdExplorer).Should().BeTrue();
    }

    [Fact]
    public async Task Accepting_again_a_request_whose_follow_was_already_written_deletes_the_request_and_keeps_one_follow()
    {
        var requestId = FollowRequestSeed.FourthExplorerPendingRequestToAlreadyFollowedThirdExplorer.Id;

        var response = await PostAsync(ClientFor(ThirdExplorer), $"/api/social/follows/requests/{requestId}/accept");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        RequestExists(requestId).Should().BeFalse();
        CountFollows(FourthExplorer, ThirdExplorer).Should().Be(1);
    }

    [Fact]
    public async Task Only_the_recipient_can_accept_a_request()
    {
        var before = GetStoredState();
        var requestId = FollowRequestSeed.SecondExplorerPendingRequestToExplorer.Id;

        var response = await PostAsync(ClientFor(Administrator), $"/api/social/follows/requests/{requestId}/accept");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_request_that_does_not_exist_cannot_be_accepted()
    {
        var before = GetStoredState();

        var response = await PostAsync(ClientFor(Explorer), $"/api/social/follows/requests/{Guid.NewGuid()}/accept");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    // ---- Rejecting requests ----

    [Fact]
    public async Task Rejecting_a_request_deletes_it_without_a_follow()
    {
        var requestId = FollowRequestSeed.SecondExplorerPendingRequestToExplorer.Id;

        var response = await PostAsync(ClientFor(Explorer), $"/api/social/follows/requests/{requestId}/reject");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        RequestExists(requestId).Should().BeFalse();
        IsFollowing(SecondExplorer, Explorer).Should().BeFalse();
    }

    [Fact]
    public async Task Rejecting_a_request_whose_follow_was_already_written_deletes_both_the_follow_and_the_request()
    {
        var requestId = FollowRequestSeed.FourthExplorerPendingRequestToAlreadyFollowedThirdExplorer.Id;

        var response = await PostAsync(ClientFor(ThirdExplorer), $"/api/social/follows/requests/{requestId}/reject");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        RequestExists(requestId).Should().BeFalse();
        IsFollowing(FourthExplorer, ThirdExplorer).Should().BeFalse();
    }

    [Fact]
    public async Task Only_the_recipient_can_reject_a_request()
    {
        var before = GetStoredState();
        var requestId = FollowRequestSeed.SecondExplorerPendingRequestToExplorer.Id;

        var response = await PostAsync(ClientFor(Administrator), $"/api/social/follows/requests/{requestId}/reject");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_request_that_does_not_exist_cannot_be_rejected()
    {
        var before = GetStoredState();

        var response = await PostAsync(ClientFor(Explorer), $"/api/social/follows/requests/{Guid.NewGuid()}/reject");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    // ---- Removing followers ----

    [Fact]
    public async Task A_user_can_remove_a_follower()
    {
        var response = await DeleteAsync(ClientFor(SecondExplorer), $"/api/social/follows/followers/{Administrator}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        IsFollowing(Administrator, SecondExplorer).Should().BeFalse();
        IsFollowing(SecondExplorer, Administrator).Should().BeTrue();
    }

    [Fact]
    public async Task A_user_cannot_remove_a_user_who_does_not_follow_them()
    {
        var before = GetStoredState();

        var response = await DeleteAsync(ClientFor(Administrator), $"/api/social/follows/followers/{Explorer}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    [Fact]
    public async Task A_user_cannot_remove_a_user_who_only_sent_a_pending_request()
    {
        var before = GetStoredState();

        var response = await DeleteAsync(ClientFor(Explorer), $"/api/social/follows/followers/{SecondExplorer}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        GetStoredState().Should().BeEquivalentTo(before);
    }

    // ---- Helpers ----

    private sealed record StoredState(
        List<Guid> Requests,
        List<(Guid FollowerId, Guid FollowedUserId)> Follows);

    private HttpClient ClientFor(Guid userId) =>
        Factory.CreateClientFor(userId, userId == Administrator ? "administrator" : "explorer");

    private static Task<HttpResponseMessage> SendRequestAsync(HttpClient client, Guid recipientId) =>
        client.PostAsync($"/api/social/follows/users/{recipientId}/requests", null);

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string url) => client.PostAsync(url, null);

    private static Task<HttpResponseMessage> DeleteAsync(HttpClient client, string url) => client.DeleteAsync(url);

    private bool RequestExists(Guid requestId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.FollowRequests.Any(request => request.Id == requestId);
    }

    private bool HasRequest(Guid senderId, Guid recipientId)
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return context.FollowRequests.Any(request => request.SenderId == senderId && request.RecipientId == recipientId);
    }

    private bool IsFollowing(Guid followerId, Guid followedUserId) =>
        CountFollows(followerId, followedUserId) > 0;

    private int CountFollows(Guid followerId, Guid followedUserId)
    {
        var result = Factory.GraphDriver.ExecutableQuery("""
                MATCH (:User {id: $followerId})-[follows:FOLLOWS]->(:User {id: $followedUserId})
                RETURN count(follows) AS count
                """)
            .WithParameters(new { followerId = followerId.ToString(), followedUserId = followedUserId.ToString() })
            .ExecuteAsync().GetAwaiter().GetResult();
        return (int)(long)result.Result.Single()["count"];
    }

    private StoredState GetStoredState()
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        var requests = context.FollowRequests.Select(request => request.Id).ToList();
        var result = Factory.GraphDriver.ExecutableQuery("""
                MATCH (follower:User)-[:FOLLOWS]->(followed:User)
                RETURN follower.id AS followerId, followed.id AS followedUserId
                """)
            .ExecuteAsync().GetAwaiter().GetResult();
        var follows = result.Result
            .Select(record => (
                Guid.Parse((string)record["followerId"]),
                Guid.Parse((string)record["followedUserId"])))
            .ToList();

        return new StoredState(requests, follows);
    }
}
