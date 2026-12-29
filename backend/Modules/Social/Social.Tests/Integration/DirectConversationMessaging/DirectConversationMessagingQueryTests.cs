using System.Net;
using System.Net.Http.Json;
using Exploration.Domain.Tours;
using FluentAssertions;
using Shared.Domain;
using Shared.Domain.Conversations;
using Shared.Tests;
using Social.Application.Conversations;
using Social.Application.DirectConversationMessaging;
using Social.Domain.Blogs;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.DirectConversationMessaging;

public class DirectConversationMessagingQueryTests : BaseIntegrationTest
{
    public DirectConversationMessagingQueryTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task participant_reads_the_conversation_and_its_messages()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var conversation = await client.GetFromJsonAsync<ConversationDto>(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}", JsonOptions);
        var messages = await client.GetFromJsonAsync<MessagePageDto>(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages", JsonOptions);

        conversation!.Id.Should().Be(ConversationSeed.Direct.Id);
        messages!.Items.Should().Contain(message => message.Id == ConversationSeed.ExplorersMessage.Id);
    }

    [Fact]
    public async Task outsider_cannot_read_another_conversations_history()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "explorer");

        var response = await client.GetAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task user_receives_only_conversations_they_participate_in()
    {
        var participant = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var outsider = Factory.CreateClientFor(WellKnownUsers.Administrator, "explorer");

        var mine = await participant.GetFromJsonAsync<Shared.Domain.PageResult<ConversationSummaryDto>>(
            "/api/social/conversations/mine", JsonOptions);
        var outsiders = await outsider.GetFromJsonAsync<Shared.Domain.PageResult<ConversationSummaryDto>>(
            "/api/social/conversations/mine", JsonOptions);

        mine!.Items.Should().ContainSingle(value => value.Id == ConversationSeed.Direct.Id);
        outsiders!.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task overview_lists_only_conversations_with_messages_from_the_latest_message()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var mine = await client.GetFromJsonAsync<PageResult<ConversationSummaryDto>>(
            "/api/social/conversations/mine", JsonOptions);

        Guid[] expected = [ConversationSeed.Direct.Id, ConversationSeed.WithDeletedLastMessage.Id];
        mine!.Items.Select(conversation => conversation.Id).Should().Equal(expected);
        mine.TotalCount.Should().Be(expected.Length);
    }

    [Fact]
    public async Task overview_counts_only_unread_messages_of_the_other_participant_that_are_not_deleted()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        ChatMessage[] unread = [ConversationSeed.ThirdExplorersUnreadMessage];

        var mine = await client.GetFromJsonAsync<PageResult<ConversationSummaryDto>>(
            "/api/social/conversations/mine", JsonOptions);

        mine!.Items.Single(conversation => conversation.Id == ConversationSeed.WithDeletedLastMessage.Id)
            .UnreadCount.Should().Be(unread.Length);
    }

    [Fact]
    public async Task overview_shows_a_deleted_last_message_as_deleted_without_its_content()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var mine = await client.GetFromJsonAsync<PageResult<ConversationSummaryDto>>(
            "/api/social/conversations/mine", JsonOptions);

        var summary = mine!.Items.Single(
            conversation => conversation.Id == ConversationSeed.WithDeletedLastMessage.Id);
        summary.IsLastMessageDeleted.Should().BeTrue();
        summary.LastMessageContent.Should().BeNull();
    }

    [Fact]
    public async Task cursors_load_older_messages_and_catch_up_newer_messages_without_duplicates()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var baseUrl = $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages";

        var latest = await client.GetFromJsonAsync<MessagePageDto>($"{baseUrl}?pageSize=1", JsonOptions);
        var latestCursor = latest!.NextCursor!;
        var older = await client.GetFromJsonAsync<MessagePageDto>(
            $"{baseUrl}?pageSize=1&cursorCreatedAt={Uri.EscapeDataString(latestCursor.CreatedAt.ToString("O"))}&cursorId={latestCursor.Id}",
            JsonOptions);
        var olderCursor = older!.NextCursor!;
        var caughtUp = await client.GetFromJsonAsync<MessagePageDto>(
            $"{baseUrl}?pageSize=10&afterCursor=true&cursorCreatedAt={Uri.EscapeDataString(olderCursor.CreatedAt.ToString("O"))}&cursorId={olderCursor.Id}",
            JsonOptions);

        latest.Items.Should().ContainSingle(message => message.Id == ConversationSeed.SecondExplorersMessage.Id);
        older.Items.Should().ContainSingle(message => message.Id == ConversationSeed.ExplorersMessage.Id);
        caughtUp!.Items.Should().ContainSingle(message => message.Id == ConversationSeed.SecondExplorersMessage.Id);
    }

    public static TheoryData<Guid, Guid, bool> UsersWithAndWithoutAConnection => new()
    {
        // They follow each other.
        { FollowSeed.SecondDemoExplorer, FollowSeed.ThirdDemoExplorer, true },
        // Only one of them follows the other.
        { FollowSeed.DemoExplorer, FollowSeed.SecondDemoExplorer, false },
        { FollowSeed.SecondDemoExplorer, FollowSeed.DemoExplorer, false },
        // They share an active club.
        { WellKnownUsers.Administrator, FollowSeed.DemoExplorer, true },
        // They share only a closed club.
        { FollowSeed.ThirdExplorer, FollowSeed.SecondDemoExplorer, false },
        // The searching user is in the found user's audience, and the other way round.
        { FollowSeed.FourthExplorer, FollowSeed.SecondDemoExplorer, true },
        { FollowSeed.FourthExplorer, FollowSeed.DemoExplorer, true },
        // The found user has left the searching user's audience.
        { WellKnownUsers.SecondExplorer, FollowSeed.ThirdDemoExplorer, false },
        // Users find themselves, but cannot message themselves.
        { FollowSeed.DemoExplorer, FollowSeed.DemoExplorer, false }
    };

    [Theory]
    [MemberData(nameof(UsersWithAndWithoutAConnection))]
    public async Task user_search_tells_who_the_user_can_message(Guid userId, Guid foundUserId, bool canMessage)
    {
        var client = Factory.CreateClientFor(userId, "explorer");

        var found = await client.GetFromJsonAsync<UserSearchPageDto>(
            "/api/social/conversations/users?searchTerm=@explorer.dev&pageSize=100", JsonOptions);

        found!.Items.Single(user => user.UserId == foundUserId).CanMessage.Should().Be(canMessage);
    }

    [Fact]
    public async Task conversation_of_connected_users_allows_messaging()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var conversation = await client.GetFromJsonAsync<ConversationDto>(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}", JsonOptions);

        conversation!.CanMessage.Should().BeTrue();
    }

    [Fact]
    public async Task conversation_of_users_who_are_not_connected_is_returned_without_permission_to_message()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var conversation = await client.GetFromJsonAsync<ConversationDto>(
            $"/api/social/conversations/{ConversationSeed.WithDeletedLastMessage.Id}", JsonOptions);

        conversation!.Id.Should().Be(ConversationSeed.WithDeletedLastMessage.Id);
        conversation.CanMessage.Should().BeFalse();
    }

    [Fact]
    public async Task messages_carry_the_card_of_published_content_and_only_mark_the_rest_as_unavailable()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var tour = TourSeed.PublishedNightSky;
        var blog = BlogSeed.PublishedRiverbank;

        var messages = await client.GetFromJsonAsync<MessagePageDto>(
            $"/api/social/conversations/{ConversationSeed.WithDeletedLastMessage.Id}/messages", JsonOptions);

        var attachments = messages!.Items.ToDictionary(message => message.Id, message => message.Attachment);
        attachments[ConversationSeed.ExplorersMessageWithPublishedTour.Id].Should().Be(
            new MessageAttachmentDto(MessageAttachmentType.Tour, tour.Id, true, tour.Name, tour.Description));
        attachments[ConversationSeed.ExplorersMessageWithPublishedBlog.Id].Should().Be(
            new MessageAttachmentDto(MessageAttachmentType.Blog, blog.Id, true, blog.Title, blog.Description));
        attachments[ConversationSeed.ExplorersMessageWithArchivedTour.Id].Should().Be(
            new MessageAttachmentDto(
                MessageAttachmentType.Tour, TourSeed.ArchivedOldRailway.Id, false, null, null));
        attachments[ConversationSeed.ExplorersMessageWithArchivedBlog.Id].Should().Be(
            new MessageAttachmentDto(
                MessageAttachmentType.Blog, BlogSeed.ArchivedLakeTrip.Id, false, null, null));
        attachments[ConversationSeed.ThirdExplorersUnreadMessage.Id].Should().BeNull();
    }

    [Fact]
    public async Task attachment_options_are_the_published_blogs_whose_title_contains_the_text()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = BlogSeed.All
            .Where(blog => blog.Status == BlogStatus.Published && blog.Title.ToLower().Contains("na"))
            .Select(blog => new AttachmentOptionDto(blog.Id, blog.Title));

        var options = await client.GetFromJsonAsync<PageResult<AttachmentOptionDto>>(
            "/api/social/conversations/attachment-options?type=Blog&nameFragment=NA&pageSize=100", JsonOptions);

        options!.Items.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task attachment_options_are_the_published_tours_whose_name_contains_the_text()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expected = TourSeed.All
            .Where(tour => tour.Status == TourStatus.Published && tour.Name.ToLower().Contains("novog sada"))
            .Select(tour => new AttachmentOptionDto(tour.Id, tour.Name));

        var options = await client.GetFromJsonAsync<PageResult<AttachmentOptionDto>>(
            "/api/social/conversations/attachment-options?type=Tour&nameFragment=NOVOG%20SADA&pageSize=100",
            JsonOptions);

        options!.Items.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task attachment_options_return_the_requested_page_with_the_count_of_all_found_items()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var publishedCount = BlogSeed.All.Count(blog => blog.Status == BlogStatus.Published);

        var options = await client.GetFromJsonAsync<PageResult<AttachmentOptionDto>>(
            $"/api/social/conversations/attachment-options?type=Blog&nameFragment=&page=2&pageSize={publishedCount - 1}",
            JsonOptions);

        options!.Items.Should().ContainSingle();
        options.TotalCount.Should().Be(publishedCount);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("_")]
    public async Task attachment_search_treats_wildcard_characters_as_plain_text(string nameFragment)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var options = await client.GetFromJsonAsync<PageResult<AttachmentOptionDto>>(
            $"/api/social/conversations/attachment-options?type=Blog&nameFragment={Uri.EscapeDataString(nameFragment)}",
            JsonOptions);

        options!.Items.Should().BeEmpty();
    }
}
