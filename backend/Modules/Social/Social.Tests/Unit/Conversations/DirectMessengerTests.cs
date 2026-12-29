using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Social.Domain.Conversations;
using Xunit;

namespace Social.Tests.Unit.Conversations;

public class DirectMessengerTests
{
    private static readonly DateTime Now = new(2026, 12, 29, 10, 0, 0, DateTimeKind.Utc);
    private static readonly UserConnection NotConnected = new(true, false, false, false);

    private readonly Guid _senderId = Guid.NewGuid();
    private readonly Conversation _conversation;
    private readonly DirectMessenger _messenger = new();

    public DirectMessengerTests()
    {
        _conversation = Conversation.CreateDirect(_senderId, Guid.NewGuid());
    }

    [Fact]
    public void A_message_to_a_user_the_sender_is_no_longer_connected_with_is_rejected()
    {
        var act = () => _messenger.Send(_conversation, _senderId, "Zdravo", null, NotConnected, Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_message_cannot_be_edited_after_the_users_are_no_longer_connected()
    {
        var message = _conversation.CreateMessage(_senderId, "Zdravo", Now);

        var act = () => _messenger.Edit(message, _senderId, "Izmena", NotConnected, Now.AddMinutes(1));

        act.Should().Throw<DomainException>();
        message.Content!.Value.Should().Be("Zdravo");
        message.EditedAt.Should().BeNull();
    }
}
