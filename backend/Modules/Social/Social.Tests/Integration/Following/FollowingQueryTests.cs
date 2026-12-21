using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain;
using Shared.Tests;
using Social.Application.Following;
using Social.Domain.Following;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.Following;

public class FollowingQueryTests : BaseIntegrationTest
{
    public FollowingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Follow_status_is_follow_when_the_users_have_no_relationship()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var status = await GetAsync<FollowStatusDto>(
            client, $"/api/social/follows/users/{WellKnownUsers.Explorer}/status");

        status.Status.Should().Be(FollowStatus.Follow);
    }

    [Fact]
    public async Task Follow_status_is_pending_when_the_user_has_a_pending_request_to_the_other_user()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var status = await GetAsync<FollowStatusDto>(
            client, $"/api/social/follows/users/{WellKnownUsers.Explorer}/status");

        status.Status.Should().Be(FollowStatus.Pending);
    }

    [Fact]
    public async Task Follow_status_is_following_when_the_user_follows_the_other_user()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var status = await GetAsync<FollowStatusDto>(
            client, $"/api/social/follows/users/{WellKnownUsers.SecondExplorer}/status");

        status.Status.Should().Be(FollowStatus.Following);
    }

    [Fact]
    public async Task Sent_requests_list_contains_the_users_pending_requests()
    {
        var expectedRequestIds = FollowRequestSeed.All
            .Where(request => request.SenderId == WellKnownUsers.SecondExplorer)
            .Select(request => request.Id);
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var requests = await GetAsync<List<SentFollowRequestDto>>(client, "/api/social/follows/requests/sent");

        requests.Select(request => request.Id).Should().BeEquivalentTo(expectedRequestIds);
    }

    [Fact]
    public async Task Followed_users_list_contains_followed_users_but_not_pending_requests()
    {
        var expectedUserIds = FollowSeed.All
            .Where(follow => follow.FollowerId == WellKnownUsers.SecondExplorer)
            .Select(follow => follow.FollowedUserId);
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var followedUsers = await GetAsync<List<FollowedUserDto>>(client, "/api/social/follows/following");

        var followedUserIds = followedUsers.Select(user => user.UserId).ToList();
        followedUserIds.Should().BeEquivalentTo(expectedUserIds);
        followedUserIds.Should().NotContain(FollowRequestSeed.SecondExplorerPendingRequestToExplorer.RecipientId);
    }

    [Fact]
    public async Task Received_requests_list_contains_the_pending_requests_addressed_to_the_user()
    {
        var expectedRequestIds = FollowRequestSeed.All
            .Where(request => request.RecipientId == WellKnownUsers.Explorer)
            .Select(request => request.Id);
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var requests = await GetAsync<List<ReceivedFollowRequestDto>>(client, "/api/social/follows/requests/received");

        requests.Select(request => request.Id).Should().BeEquivalentTo(expectedRequestIds);
    }

    [Fact]
    public async Task Received_requests_list_is_empty_for_a_user_without_incoming_requests()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var requests = await GetAsync<List<ReceivedFollowRequestDto>>(client, "/api/social/follows/requests/received");

        requests.Should().BeEmpty();
    }

    [Fact]
    public async Task Followers_list_shows_only_users_who_currently_follow_the_user()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var followers = await GetAsync<List<FollowerDto>>(client, "/api/social/follows/followers");

        followers.Select(follower => follower.UserId).Should().BeEquivalentTo([WellKnownUsers.SecondExplorer]);
    }

    [Fact]
    public async Task Followers_list_flags_a_follower_the_user_follows_back()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var followers = await GetAsync<List<FollowerDto>>(client, "/api/social/follows/followers");

        followers.Should().ContainSingle(follower => follower.UserId == WellKnownUsers.SecondExplorer)
            .Which.IsFollowedBack.Should().BeTrue();
    }

    [Fact]
    public async Task Followers_list_is_empty_for_a_user_whose_only_incoming_request_is_pending()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var followers = await GetAsync<List<FollowerDto>>(client, "/api/social/follows/followers");

        followers.Should().BeEmpty();
    }

    [Fact]
    public async Task Followers_list_flags_a_follower_the_user_does_not_follow_back()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdExplorer, "explorer");

        var followers = await GetAsync<List<FollowerDto>>(client, "/api/social/follows/followers");

        followers.Should().ContainSingle(follower => follower.UserId == WellKnownUsers.Administrator)
            .Which.IsFollowedBack.Should().BeFalse();
    }

    [Fact]
    public async Task Followed_users_list_shows_the_email_of_each_followed_user()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");

        var followedUsers = await GetAsync<List<FollowedUserDto>>(client, "/api/social/follows/following");

        followedUsers.Should().ContainSingle(user => user.UserId == FollowSeed.SecondDemoExplorer)
            .Which.Email.Should().Be(FollowSeed.SecondDemoExplorerEmail);
    }

    [Fact]
    public async Task Followers_list_shows_the_email_of_each_follower()
    {
        var client = Factory.CreateClientFor(FollowSeed.SecondDemoExplorer, "explorer");

        var followers = await GetAsync<List<FollowerDto>>(client, "/api/social/follows/followers");

        followers.Should().ContainSingle(follower => follower.UserId == FollowSeed.DemoExplorer)
            .Which.Email.Should().Be(FollowSeed.DemoExplorerEmail);
    }

    [Fact]
    public async Task Sent_requests_list_shows_the_email_of_each_recipient()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");

        var requests = await GetAsync<List<SentFollowRequestDto>>(client, "/api/social/follows/requests/sent");

        requests.Should().ContainSingle(request => request.RecipientId == FollowSeed.ThirdDemoExplorer)
            .Which.Email.Should().Be(FollowSeed.ThirdDemoExplorerEmail);
    }

    [Fact]
    public async Task Received_requests_list_shows_the_email_of_each_sender()
    {
        var client = Factory.CreateClientFor(FollowSeed.ThirdDemoExplorer, "explorer");

        var requests = await GetAsync<List<ReceivedFollowRequestDto>>(client, "/api/social/follows/requests/received");

        requests.Should().ContainSingle(request => request.SenderId == FollowSeed.DemoExplorer)
            .Which.Email.Should().Be(FollowSeed.DemoExplorerEmail);
    }

    [Fact]
    public async Task A_user_without_an_identity_record_is_listed_without_an_email()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var followers = await GetAsync<List<FollowerDto>>(client, "/api/social/follows/followers");

        followers.Should().ContainSingle(follower => follower.UserId == WellKnownUsers.SecondExplorer)
            .Which.Email.Should().BeNull();
    }

    [Fact]
    public async Task Search_results_show_each_found_users_email_and_follow_status()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");

        var result = await GetAsync<PageResult<FollowableUserDto>>(
            client, "/api/social/follows/users/search?searchTerm=explorer.dev&page=1&pageSize=100");

        result.Items.Should().ContainEquivalentOf(new FollowableUserDto(
            FollowSeed.SecondDemoExplorer, FollowSeed.SecondDemoExplorerEmail, FollowStatus.Following));
        result.Items.Should().ContainEquivalentOf(new FollowableUserDto(
            FollowSeed.ThirdDemoExplorer, FollowSeed.ThirdDemoExplorerEmail, FollowStatus.Pending));
        result.Items
            .Where(user => user.UserId != FollowSeed.SecondDemoExplorer && user.UserId != FollowSeed.ThirdDemoExplorer)
            .Should().NotBeEmpty()
            .And.OnlyContain(user => user.Status == FollowStatus.Follow);
    }

    [Fact]
    public async Task Search_results_never_contain_the_searching_user()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");

        var result = await GetAsync<PageResult<FollowableUserDto>>(
            client, $"/api/social/follows/users/search?searchTerm={FollowSeed.DemoExplorerEmail}&page=1&pageSize=100");

        result.Items.Should().NotContain(user => user.UserId == FollowSeed.DemoExplorer);
    }

    [Fact]
    public async Task User_page_shows_the_other_users_email_and_the_users_follow_status_toward_them()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");

        var user = await GetAsync<FollowableUserDto>(
            client, $"/api/social/follows/users/{FollowSeed.SecondDemoExplorer}");

        user.Should().Be(new FollowableUserDto(
            FollowSeed.SecondDemoExplorer, FollowSeed.SecondDemoExplorerEmail, FollowStatus.Following));
    }

    [Fact]
    public async Task User_page_of_an_unknown_user_is_not_found()
    {
        var client = Factory.CreateClientFor(FollowSeed.DemoExplorer, "explorer");

        var response = await client.GetAsync($"/api/social/follows/users/{Guid.NewGuid()}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private static async Task<T> GetAsync<T>(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }
}
