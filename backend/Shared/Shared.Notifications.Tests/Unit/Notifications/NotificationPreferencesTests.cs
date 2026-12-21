using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Domain.Notifications;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Unit.Notifications;

public class NotificationPreferencesTests
{
    private static readonly NotificationType Gift = new("payment.gift-card-received");
    private static readonly NotificationType Club = new("social.club-invitation");

    [Fact]
    public void Owner_can_disable_a_type_but_another_user_cannot_change_preferences()
    {
        var preferences = new NotificationPreferences(WellKnownUsers.Explorer);

        preferences.Disable(WellKnownUsers.Explorer, Gift);
        var act = () => preferences.Enable(WellKnownUsers.SecondExplorer, Gift);

        preferences.IsDisabled(Gift).Should().BeTrue();
        act.Should().Throw<NotFoundException>();
        preferences.IsDisabled(Gift).Should().BeTrue();
    }

    [Fact]
    public void Disable_all_does_not_disable_a_type_added_later()
    {
        var preferences = new NotificationPreferences(WellKnownUsers.Explorer);

        preferences.DisableAll(WellKnownUsers.Explorer, [Gift]);

        preferences.IsDisabled(Gift).Should().BeTrue();
        preferences.IsDisabled(Club).Should().BeFalse();
    }

    [Fact]
    public void Disabled_type_is_recognized_and_can_be_enabled_again()
    {
        var preferences = new NotificationPreferences(WellKnownUsers.Explorer);

        preferences.Disable(WellKnownUsers.Explorer, Gift);
        preferences.IsDisabled(Gift).Should().BeTrue();
        preferences.Enable(WellKnownUsers.Explorer, Gift);

        preferences.IsDisabled(Gift).Should().BeFalse();
    }
}
