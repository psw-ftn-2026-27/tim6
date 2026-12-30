using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Xunit;

namespace Shared.Conversations.Tests.Unit.Conversations;

public class ConversationReaderTests
{
    private static readonly DateTime Now = new(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Author = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Reader = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid Outsider = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private readonly ConversationReader _reader = new();

    [Fact]
    public void message_of_the_other_participant_records_when_it_was_read()
    {
        var conversation = Conversation.CreateDirect(Author, Reader);
        var message = conversation.CreateMessage(Author, "Hello", Now);

        _reader.MarkAsRead(conversation, Reader, [message], Now.AddMinutes(1));

        message.ReadAt.Should().Be(Now.AddMinutes(1));
    }

    [Fact]
    public void outsider_cannot_mark_messages_as_read()
    {
        var conversation = Conversation.CreateDirect(Author, Reader);
        var message = conversation.CreateMessage(Author, "Hello", Now);

        var reading = () => _reader.MarkAsRead(conversation, Outsider, [message], Now.AddMinutes(1));

        reading.Should().Throw<DomainException>();
        message.ReadAt.Should().BeNull();
    }

    [Fact]
    public void message_of_another_conversation_is_rejected_before_any_message_is_marked_as_read()
    {
        var conversation = Conversation.CreateDirect(Author, Reader);
        var message = conversation.CreateMessage(Author, "Hello", Now);
        var foreignMessage = Conversation.CreateDirect(Author, Reader).CreateMessage(Author, "Hello", Now);

        var reading = () => _reader.MarkAsRead(
            conversation, Reader, [message, foreignMessage], Now.AddMinutes(1));

        reading.Should().Throw<DomainException>();
        message.ReadAt.Should().BeNull();
        foreignMessage.ReadAt.Should().BeNull();
    }
}
