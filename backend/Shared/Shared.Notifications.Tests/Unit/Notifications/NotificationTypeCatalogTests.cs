using FluentAssertions;
using Shared.Application.Notifications;
using Shared.Contracts.Notifications;
using Shared.Domain.Exceptions;
using Xunit;

namespace Shared.Notifications.Tests.Unit.Notifications;

public class NotificationTypeCatalogTests
{
    [Fact]
    public void Description_is_required_for_a_registered_type()
    {
        var act = () => new NotificationTypeCatalog(
            [new NotificationTypeDescription("payment.gift-card-received", "Gift card received", " ")]);

        act.Should().Throw<DomainException>();
    }
}
