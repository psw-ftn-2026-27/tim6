using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Tests;
using Social.Application.DirectConversationMessaging;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.DirectConversationMessaging;

public class DirectConversationMessagingCommandTests : BaseIntegrationTest
{
    public DirectConversationMessagingCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task opening_the_same_direct_conversation_returns_the_existing_conversation()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var beforeContext = Factory.CreateContext<SocialDbContext>();
        var before = beforeContext.Conversations.Count();

        var response = await client.PostAsync(
            $"/api/social/conversations/direct/{WellKnownUsers.SecondExplorer}", null);

        response.EnsureSuccessStatusCode();
        (await response.Content.ReadFromJsonAsync<Guid>()).Should().Be(ConversationSeed.Direct.Id);
        using var context = Factory.CreateContext<SocialDbContext>();
        context.Conversations.Should().HaveCount(before);
    }

    [Fact]
    public async Task opening_a_direct_conversation_with_self_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(
            $"/api/social/conversations/direct/{WellKnownUsers.Explorer}", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task opening_a_direct_conversation_with_a_missing_user_is_rejected()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(
            $"/api/social/conversations/direct/{Guid.NewGuid()}", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task participant_sends_a_message_that_is_stored_with_their_identity()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("Nova poruka"));

        response.EnsureSuccessStatusCode();
        var id = await response.Content.ReadFromJsonAsync<Guid>();
        using var context = Factory.CreateContext<SocialDbContext>();
        context.ChatMessages.Single(message => message.Id == id).AuthorId.Should().Be(WellKnownUsers.SecondExplorer);
    }

    [Fact]
    public async Task conversation_the_user_does_not_participate_in_does_not_exist_for_them_when_sending()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "explorer");
        using var beforeContext = Factory.CreateContext<SocialDbContext>();
        var before = beforeContext.ChatMessages.Count();

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("Nedozvoljena poruka"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var afterContext = Factory.CreateContext<SocialDbContext>();
        afterContext.ChatMessages.Should().HaveCount(before);
    }

    [Fact]
    public async Task empty_message_is_rejected_without_being_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var beforeContext = Factory.CreateContext<SocialDbContext>();
        var before = beforeContext.ChatMessages.Count();

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("   "));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var afterContext = Factory.CreateContext<SocialDbContext>();
        afterContext.ChatMessages.Should().HaveCount(before);
    }

    [Fact]
    public async Task unauthenticated_user_cannot_send_to_a_direct_conversation()
    {
        var response = await Factory.CreateClient().PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("Nedozvoljena poruka"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task opening_a_conversation_marks_only_its_messages_from_the_other_participant_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<SocialDbContext>();
        context.ChatMessages.Single(message => message.Id == ConversationSeed.SecondExplorersMessage.Id)
            .ReadAt.Should().NotBeNull();
        context.ChatMessages.Single(message => message.Id == ConversationSeed.ThirdExplorersUnreadMessage.Id)
            .ReadAt.Should().BeNull();
    }

    [Fact]
    public async Task outsider_cannot_mark_the_messages_of_a_conversation_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "explorer");

        var response = await client.PostAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var context = Factory.CreateContext<SocialDbContext>();
        context.ChatMessages.Where(message => message.ConversationId == ConversationSeed.Direct.Id).ToList()
            .Should().OnlyContain(message => message.ReadAt == null);
    }

    [Fact]
    public async Task messages_of_a_missing_conversation_cannot_be_marked_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PostAsync($"/api/social/conversations/{Guid.NewGuid()}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task unauthenticated_user_cannot_mark_messages_as_read()
    {
        var response = await Factory.CreateClient().PostAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task unauthenticated_user_cannot_negotiate_a_realtime_connection()
    {
        var response = await Factory.CreateClient().PostAsync(
            "/hubs/social/conversations/negotiate?negotiateVersion=1", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task authenticated_realtime_connection_accepts_the_signalr_query_token()
    {
        var token = Factory.CreateAccessToken(WellKnownUsers.Explorer, "explorer");

        var response = await Factory.CreateClient().PostAsync(
            $"/hubs/social/conversations/negotiate?negotiateVersion=1&access_token={Uri.EscapeDataString(token)}",
            null);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task author_deletes_their_message_without_leaving_its_content()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.DeleteAsync(
            $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}");
        var messages = await client.GetFromJsonAsync<Social.Application.Conversations.MessagePageDto>(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        messages!.Items.Single(value => value.Id == ConversationSeed.ExplorersMessage.Id)
            .Content.Should().BeNull();
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.ChatMessages.Single(message => message.Id == ConversationSeed.ExplorersMessage.Id);
        stored.Content.Should().BeNull();
        stored.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task ordinary_participant_cannot_delete_another_participants_message()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.DeleteAsync(
            $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task deleted_message_cannot_be_deleted_again()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var url = $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}";

        (await client.DeleteAsync(url)).StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.DeleteAsync(url)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task connected_user_sends_a_message_that_is_stored_with_its_text_time_and_attachment()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var sentAfter = DateTime.UtcNow;

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("Pogledaj ovu turu", new SendAttachmentDto(
                MessageAttachmentType.Tour, TourSeed.PublishedNightSky.Id)),
            JsonOptions);

        response.EnsureSuccessStatusCode();
        var id = await response.Content.ReadFromJsonAsync<Guid>();
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.ChatMessages.Single(message => message.Id == id);
        stored.Content!.Value.Should().Be("Pogledaj ovu turu");
        stored.CreatedAt.Should().BeOnOrAfter(sentAfter.AddMilliseconds(-1));
        stored.Attachment.Should().Be(
            new MessageAttachment(MessageAttachmentType.Tour, TourSeed.PublishedNightSky.Id));
    }

    [Fact]
    public async Task message_between_users_who_are_not_connected_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var beforeContext = Factory.CreateContext<SocialDbContext>();
        var before = beforeContext.ChatMessages.Count();

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.WithDeletedLastMessage.Id}/messages",
            new SendMessageDto("Da li ideš na turu?"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var afterContext = Factory.CreateContext<SocialDbContext>();
        afterContext.ChatMessages.Should().HaveCount(before);
    }

    [Theory]
    [InlineData(MessageAttachmentType.Tour)]
    [InlineData(MessageAttachmentType.Blog)]
    public async Task message_with_an_attachment_that_does_not_exist_is_not_stored(MessageAttachmentType type)
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var beforeContext = Factory.CreateContext<SocialDbContext>();
        var before = beforeContext.ChatMessages.Count();

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("Pogledaj ovo", new SendAttachmentDto(type, Guid.NewGuid())),
            JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var afterContext = Factory.CreateContext<SocialDbContext>();
        afterContext.ChatMessages.Should().HaveCount(before);
    }

    [Fact]
    public async Task message_with_an_archived_tour_is_not_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var beforeContext = Factory.CreateContext<SocialDbContext>();
        var before = beforeContext.ChatMessages.Count();

        var response = await client.PostAsJsonAsync(
            $"/api/social/conversations/{ConversationSeed.Direct.Id}/messages",
            new SendMessageDto("Pogledaj ovo", new SendAttachmentDto(
                MessageAttachmentType.Tour, TourSeed.ArchivedOldRailway.Id)),
            JsonOptions);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var afterContext = Factory.CreateContext<SocialDbContext>();
        afterContext.ChatMessages.Should().HaveCount(before);
    }

    [Fact]
    public async Task author_edits_their_message_and_the_new_text_and_time_of_editing_are_stored()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync(
            $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}",
            new EditMessageDto("Izmenjen pozdrav"));

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.ChatMessages.Single(message => message.Id == ConversationSeed.ExplorersMessage.Id);
        stored.Content!.Value.Should().Be("Izmenjen pozdrav");
        stored.EditedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task editing_another_participants_message_changes_nothing()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");

        var response = await client.PutAsJsonAsync(
            $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}",
            new EditMessageDto("Tuđa izmena"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        AssertExplorersMessageIsUnchanged();
    }

    [Fact]
    public async Task message_of_a_conversation_the_user_does_not_participate_in_does_not_exist_for_them()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "explorer");

        var response = await client.PutAsJsonAsync(
            $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}",
            new EditMessageDto("Tuđa izmena"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        AssertExplorersMessageIsUnchanged();
    }

    [Fact]
    public async Task unauthenticated_user_cannot_edit_a_message()
    {
        var response = await Factory.CreateClient().PutAsJsonAsync(
            $"/api/social/conversations/messages/{ConversationSeed.ExplorersMessage.Id}",
            new EditMessageDto("Nedozvoljena izmena"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private void AssertExplorersMessageIsUnchanged()
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.ChatMessages.Single(message => message.Id == ConversationSeed.ExplorersMessage.Id);
        stored.Content.Should().Be(ConversationSeed.ExplorersMessage.Content);
        stored.EditedAt.Should().BeNull();
    }
}
