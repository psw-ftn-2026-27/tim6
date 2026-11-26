using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Following;
using Xunit;

namespace Social.Tests.Unit.Following;

public class FollowRequestProcessorTests
{
    private readonly Guid _senderId = Guid.NewGuid();
    private readonly Guid _recipientId = Guid.NewGuid();
    private readonly FollowRequestProcessor _processor = new();

    [Fact]
    public void A_request_waits_for_an_answer_when_the_recipient_does_not_follow_the_sender()
    {
        var outcome = _processor.Send(_senderId, _recipientId, null, null, null);

        outcome.Request!.SenderId.Should().Be(_senderId);
        outcome.Request.RecipientId.Should().Be(_recipientId);
        outcome.Follow.Should().BeNull();
    }

    [Fact]
    public void The_sender_follows_at_once_without_a_request_if_the_recipient_already_follows_the_sender()
    {
        var recipientFollowsSender = new Follow(_recipientId, _senderId);

        var outcome = _processor.Send(_senderId, _recipientId, null, null, recipientFollowsSender);

        outcome.Request.Should().BeNull();
        outcome.Follow!.FollowerId.Should().Be(_senderId);
        outcome.Follow.FollowedUserId.Should().Be(_recipientId);
    }

    [Fact]
    public void A_user_cannot_send_a_request_to_a_user_they_already_follow()
    {
        var existingFollow = new Follow(_senderId, _recipientId);

        var act = () => _processor.Send(_senderId, _recipientId, existingFollow, null, null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_user_cannot_send_a_second_request_while_one_is_pending()
    {
        var pendingRequest = new FollowRequest(_senderId, _recipientId);

        var act = () => _processor.Send(_senderId, _recipientId, null, pendingRequest, null);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Accepting_a_request_makes_only_the_sender_follow_when_no_reverse_request_is_pending()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var follows = _processor.Accept(request, _recipientId, null);

        follows.Should().ContainSingle()
            .Which.Should().BeEquivalentTo(new { FollowerId = _senderId, FollowedUserId = _recipientId });
    }

    [Fact]
    public void Accepting_a_request_also_makes_the_recipient_follow_when_they_have_a_pending_request_to_the_sender()
    {
        var request = new FollowRequest(_senderId, _recipientId);
        var reversePendingRequest = new FollowRequest(_recipientId, _senderId);

        var follows = _processor.Accept(request, _recipientId, reversePendingRequest);

        follows.Select(follow => (follow.FollowerId, follow.FollowedUserId)).Should().BeEquivalentTo(
            [(_senderId, _recipientId), (_recipientId, _senderId)]);
    }
}
