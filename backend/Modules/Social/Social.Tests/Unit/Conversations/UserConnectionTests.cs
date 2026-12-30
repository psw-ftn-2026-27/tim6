using FluentAssertions;
using Social.Domain.Conversations;
using Xunit;

namespace Social.Tests.Unit.Conversations;

public class UserConnectionTests
{
    [Fact]
    public void Users_who_follow_each_other_can_message_each_other()
    {
        var connection = new UserConnection(true, true, false, false);

        connection.CanMessage.Should().BeTrue();
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void Users_who_do_not_follow_each_other_both_ways_cannot_message_each_other(
        bool senderFollowsRecipient, bool recipientFollowsSender)
    {
        var connection = new UserConnection(senderFollowsRecipient, recipientFollowsSender, false, false);

        connection.CanMessage.Should().BeFalse();
    }

    [Fact]
    public void Members_of_the_same_club_can_message_each_other()
    {
        var connection = new UserConnection(false, false, true, false);

        connection.CanMessage.Should().BeTrue();
    }

    [Fact]
    public void A_member_of_the_other_users_audience_can_message_them()
    {
        var connection = new UserConnection(false, false, false, true);

        connection.CanMessage.Should().BeTrue();
    }
}
