using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Domain.Audiences;
using Xunit;

namespace Social.Tests.Unit.Audiences;

public class AudienceAnnouncerTests
{
    private const string Text = "Join me on my new tour.";
    private static readonly DateTime Now = new(2026, 12, 30, 10, 0, 0, DateTimeKind.Utc);

    private readonly Guid _authorId = Guid.NewGuid();
    private readonly PublishedTour _tour;
    private readonly AudienceAnnouncer _announcer = new();

    public AudienceAnnouncerTests()
    {
        _tour = new PublishedTour(Guid.NewGuid(), _authorId);
    }

    [Fact]
    public void An_author_cannot_announce_another_authors_tour()
    {
        var otherAuthorsTour = _tour with { AuthorId = Guid.NewGuid() };

        var act = () => _announcer.Announce(_authorId, otherAuthorsTour, Text, [Membership()], [], [], Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void An_already_announced_tour_cannot_be_announced_again()
    {
        var previous = new AudienceAnnouncement(
            _authorId, _tour.TourId, Text, Now.AddDays(-1), [new AnnouncementRecipient(Guid.NewGuid(), Guid.NewGuid())]);

        var act = () => _announcer.Announce(_authorId, _tour, Text, [Membership()], [previous], [], Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Every_active_member_gets_the_announcement_and_a_member_who_left_does_not()
    {
        var first = Membership();
        var second = Membership();
        var left = Membership();
        left.Leave();

        var delivery = _announcer.Announce(_authorId, _tour, Text, [first, second, left], [], [], Now);

        delivery.Announcement.Recipients.Select(recipient => recipient.MemberId)
            .Should().BeEquivalentTo([first.TouristId, second.TouristId]);
        delivery.Messages.Select(message => message.Id)
            .Should().BeEquivalentTo(delivery.Announcement.Recipients.Select(recipient => recipient.MessageId));
        delivery.Messages.Should().OnlyContain(message =>
            message.Content!.Value == Text
            && message.Attachment == new MessageAttachment(MessageAttachmentType.Tour, _tour.TourId));
    }

    [Fact]
    public void The_announcement_arrives_in_the_existing_conversation_and_other_members_get_a_new_one()
    {
        var withConversation = Membership();
        var withoutConversation = Membership();
        var existing = Conversation.CreateDirect(withConversation.TouristId, _authorId);

        var delivery = _announcer.Announce(
            _authorId, _tour, Text, [withConversation, withoutConversation], [], [existing], Now);

        var created = delivery.NewConversations.Should().ContainSingle().Subject;
        created.Participants.Select(participant => participant.UserId)
            .Should().BeEquivalentTo([_authorId, withoutConversation.TouristId]);
        ConversationOf(delivery, withConversation).Should().Be(existing.Id);
        ConversationOf(delivery, withoutConversation).Should().Be(created.Id);
    }

    [Fact]
    public void An_author_without_active_members_cannot_send_an_announcement()
    {
        var left = Membership();
        left.Leave();

        var act = () => _announcer.Announce(_authorId, _tour, Text, [left], [], [], Now);

        act.Should().Throw<DomainException>();
    }

    private AudienceMembership Membership()
    {
        return new AudienceMembership(Guid.NewGuid(), _authorId, Guid.NewGuid());
    }

    private static Guid ConversationOf(AnnouncementDelivery delivery, AudienceMembership membership)
    {
        var recipient = delivery.Announcement.Recipients.Single(value => value.MemberId == membership.TouristId);
        return delivery.Messages.Single(message => message.Id == recipient.MessageId).ConversationId;
    }
}
