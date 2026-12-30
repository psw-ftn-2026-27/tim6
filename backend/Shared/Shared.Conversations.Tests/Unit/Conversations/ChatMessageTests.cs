using FluentAssertions;
using Shared.Domain.Conversations;
using Shared.Domain.Exceptions;
using Xunit;

namespace Shared.Conversations.Tests.Unit.Conversations;

public class ChatMessageTests
{
    private static readonly DateTime Now = new(2026, 12, 28, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Author = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid Reader = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly MessageAttachment Attachment = new(
        MessageAttachmentType.Tour, Guid.Parse("33333333-3333-3333-3333-333333333333"));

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

    [Fact]
    public void editing_changes_the_text_and_keeps_the_attachment_and_the_time_of_reading()
    {
        var message = CreateMessage(Attachment);
        message.MarkAsRead(Reader, Now.AddMinutes(1));

        message.Edit(Author, "Hello again", Now.AddMinutes(2));

        message.Content!.Value.Should().Be("Hello again");
        message.EditedAt.Should().Be(Now.AddMinutes(2));
        message.Attachment.Should().Be(Attachment);
        message.ReadAt.Should().Be(Now.AddMinutes(1));
    }

    [Fact]
    public void user_who_is_not_the_author_cannot_edit_a_message()
    {
        var message = CreateMessage();

        var editing = () => message.Edit(Reader, "Changed", Now.AddMinutes(1));

        editing.Should().Throw<DomainException>();
        message.Content!.Value.Should().Be("Hello");
        message.EditedAt.Should().BeNull();
    }

    [Fact]
    public void deleted_message_cannot_be_edited()
    {
        var message = CreateMessage();
        message.Delete(Now.AddMinutes(1));

        var editing = () => message.Edit(Author, "Changed", Now.AddMinutes(2));

        editing.Should().Throw<DomainException>();
        message.Content.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void edited_message_still_requires_content(string content)
    {
        var message = CreateMessage(Attachment);

        var editing = () => message.Edit(Author, content, Now.AddMinutes(1));

        editing.Should().Throw<DomainException>();
        message.Content!.Value.Should().Be("Hello");
        message.EditedAt.Should().BeNull();
    }

    [Fact]
    public void deleting_a_message_removes_its_attachment()
    {
        var message = CreateMessage(Attachment);

        message.Delete(Now.AddMinutes(1));

        message.Attachment.Should().BeNull();
    }

    [Fact]
    public void deleting_a_read_message_keeps_the_time_of_reading()
    {
        var message = CreateMessage();
        message.MarkAsRead(Reader, Now.AddMinutes(1));

        message.Delete(Now.AddMinutes(2));

        message.ReadAt.Should().Be(Now.AddMinutes(1));
    }

    private static ChatMessage CreateMessage(MessageAttachment? attachment = null) =>
        Conversation.CreateDirect(Author, Reader).CreateMessage(Author, "Hello", Now, attachment);
}
