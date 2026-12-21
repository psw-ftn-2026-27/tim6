using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Notifications;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Unit.Notifications;

public class NotificationTests
{
    [Fact]
    public void Another_user_cannot_mark_a_notification_as_read()
    {
        var notification = NewNotification();

        var act = () => notification.MarkAsRead(WellKnownUsers.SecondExplorer);

        act.Should().Throw<NotFoundException>();
        notification.IsRead.Should().BeFalse();
    }

    [Fact]
    public void Another_user_cannot_delete_a_notification()
    {
        var notification = NewNotification();

        var act = () => notification.EnsureCanDelete(WellKnownUsers.SecondExplorer);

        act.Should().Throw<NotFoundException>();
    }

    [Fact]
    public void A_read_notification_cannot_be_marked_as_read_again()
    {
        var notification = NewNotification();
        notification.MarkAsRead(WellKnownUsers.Explorer);

        var act = () => notification.MarkAsRead(WellKnownUsers.Explorer);

        act.Should().Throw<DomainException>();
    }

    private static Notification NewNotification() =>
        new(WellKnownUsers.Explorer, "social.club-invitation", "Invitation", "You were invited", null);
}
