using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Following;
using Xunit;

namespace Social.Tests.Unit.Following;

public class FollowRequestTests
{
    private readonly Guid _senderId = Guid.NewGuid();
    private readonly Guid _recipientId = Guid.NewGuid();

    [Fact]
    public void A_new_request_records_who_asks_to_follow_whom()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        request.SenderId.Should().Be(_senderId);
        request.RecipientId.Should().Be(_recipientId);
    }

    [Fact]
    public void A_user_cannot_send_a_request_to_themselves()
    {
        var act = () => new FollowRequest(_senderId, _senderId);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void The_recipient_can_accept_a_request()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var follow = request.Accept(_recipientId);

        follow.FollowerId.Should().Be(_senderId);
        follow.FollowedUserId.Should().Be(_recipientId);
    }

    [Fact]
    public void The_recipient_can_reject_a_request()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var act = () => request.EnsureCanBeRejectedBy(_recipientId);

        act.Should().NotThrow();
    }

    [Fact]
    public void The_sender_can_cancel_a_request()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var act = () => request.EnsureCanBeCancelledBy(_senderId);

        act.Should().NotThrow();
    }

    [Fact]
    public void Only_the_recipient_can_accept_a_request()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var act = () => request.Accept(_senderId);

        act.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void Only_the_recipient_can_reject_a_request()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var act = () => request.EnsureCanBeRejectedBy(_senderId);

        act.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void Only_the_sender_can_cancel_a_request()
    {
        var request = new FollowRequest(_senderId, _recipientId);

        var act = () => request.EnsureCanBeCancelledBy(_recipientId);

        act.Should().Throw<NotFoundException>();
    }
}
