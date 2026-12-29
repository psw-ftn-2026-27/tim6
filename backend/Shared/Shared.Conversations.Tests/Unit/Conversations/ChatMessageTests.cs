using FluentAssertions;
using Shared.Domain.Conversations;
using Xunit;

namespace Shared.Conversations.Tests.Unit.Conversations;

public class ChatMessageTests
{
    private static readonly DateTime Now = new(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Author = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Reader = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public void repeated_reading_keeps_the_time_of_the_first_reading()
    {
        var message = CreateMessage();
        message.MarkAsRead(Reader, Now.AddMinutes(1));

        message.MarkAsRead(Reader, Now.AddMinutes(2));

        message.ReadAt.Should().Be(Now.AddMinutes(1));
    }

    [Fact]
    public void author_does_not_mark_their_own_message_as_read()
    {
        var message = CreateMessage();

        message.MarkAsRead(Author, Now.AddMinutes(1));

        message.ReadAt.Should().BeNull();
    }

    [Fact]
    public void deleted_message_does_not_become_read()
    {
        var message = CreateMessage();
        message.Delete(Now.AddMinutes(1));

        message.MarkAsRead(Reader, Now.AddMinutes(2));

        message.ReadAt.Should().BeNull();
    }

    private static ChatMessage CreateMessage() =>
        Conversation.CreateDirect(Author, Reader).CreateMessage(Author, "Hello", Now);
}
