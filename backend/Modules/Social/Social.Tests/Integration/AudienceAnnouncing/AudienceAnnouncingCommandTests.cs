using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Tests;
using Social.Application.AudienceAnnouncing;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration.AudienceAnnouncing;

public class AudienceAnnouncingCommandTests : BaseIntegrationTest
{
    private const string Url = "/api/social/audiences/announcements";
    private static readonly AnnounceTourDto StreetArt = new(TourSeed.PublishedStreetArt.Id, "Pogledajte moju novu turu.");

    public AudienceAnnouncingCommandTests(SocialApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Author_announces_a_tour_and_every_member_gets_a_message_with_the_tour()
    {
        var author = FollowSeed.DemoExplorer;
        var memberIds = AudienceMembershipSeed.All
            .Where(membership => membership.AuthorId == author && membership.LeftAt is null)
            .Select(membership => membership.TouristId)
            .ToList();
        var client = Factory.CreateClientFor(author, "explorer");

        var response = await client.PostAsJsonAsync(Url, StreetArt);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<int>()).Should().Be(memberIds.Count);
        using var context = Factory.CreateContext<SocialDbContext>();
        var stored = context.AudienceAnnouncements.Single(announcement => announcement.TourId == StreetArt.TourId);
        stored.AuthorId.Should().Be(author);
        stored.Text.Value.Should().Be(StreetArt.Text);
        stored.Recipients.Select(recipient => recipient.MemberId).Should().BeEquivalentTo(memberIds);
        foreach (var recipient in stored.Recipients)
        {
            var message = context.ChatMessages.Single(message => message.Id == recipient.MessageId);
            message.AuthorId.Should().Be(author);
            message.Content!.Value.Should().Be(StreetArt.Text);
            message.Attachment.Should().Be(new MessageAttachment(MessageAttachmentType.Tour, StreetArt.TourId));
            var conversation = context.Conversations.Single(conversation => conversation.Id == message.ConversationId);
            conversation.Participants.Select(participant => participant.UserId)
                .Should().BeEquivalentTo([author, recipient.MemberId]);
        }
    }

    [Fact]
    public async Task Announcing_an_already_announced_tour_stores_no_announcement_and_no_messages()
    {
        var announced = AudienceAnnouncementSeed.SecondExplorersForestTrail;
        var before = CountAnnouncementsAndMessages();
        var client = Factory.CreateClientFor(announced.AuthorId, "explorer");

        var response = await client.PostAsJsonAsync(Url, new AnnounceTourDto(announced.TourId, "Još jednom."));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        CountAnnouncementsAndMessages().Should().Be(before);
    }

    [Fact]
    public async Task Anonymous_user_cannot_announce_a_tour()
    {
        var client = Factory.CreateClient();

        var response = await client.PostAsJsonAsync(Url, StreetArt);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Administrator_cannot_announce_a_tour()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Administrator, "administrator");

        var response = await client.PostAsJsonAsync(Url, StreetArt);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private (int Announcements, int Messages) CountAnnouncementsAndMessages()
    {
        using var context = Factory.CreateContext<SocialDbContext>();
        return (context.AudienceAnnouncements.Count(), context.ChatMessages.Count());
    }
}
