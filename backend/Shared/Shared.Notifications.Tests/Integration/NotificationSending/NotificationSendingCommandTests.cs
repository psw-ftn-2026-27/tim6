using FluentAssertions;
using Shared.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Notifications;
using Shared.Infrastructure.Persistence;
using Shared.Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Integration.NotificationSending;

public class NotificationSendingCommandTests : BaseIntegrationTest
{
    public NotificationSendingCommandTests(SharedNotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Sending_through_the_public_contract_stores_an_unread_notification()
    {
        using var scope = Factory.Services.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<INotificationApi>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.Notifications.Count();

        await api.SendAsync(new SendNotificationDto(WellKnownUsers.SecondExplorer, "payment.gift-card-received",
            "Gift received", "You received a gift card", NotificationSeed.GiftCardId));

        await using var assertContext = Factory.CreateContext<SharedDbContext>();
        assertContext.Notifications.Count().Should().Be(countBefore + 1);
        var stored = assertContext.Notifications.Single(notification => notification.Title == "Gift received");
        stored.RecipientId.Should().Be(WellKnownUsers.SecondExplorer);
        stored.IsRead.Should().BeFalse();
        stored.EntityId.Should().Be(NotificationSeed.GiftCardId);
    }

    [Fact]
    public async Task Unregistered_type_is_rejected_without_storing_a_notification()
    {
        using var scope = Factory.Services.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<INotificationApi>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.Notifications.Count();

        Func<Task> send = () => api.SendAsync(new SendNotificationDto(WellKnownUsers.SecondExplorer,
            "unknown.type", "Unknown", "Unknown type", null));

        await send.Should().ThrowAsync<DomainException>();
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.Notifications.Count().Should().Be(countBefore);
    }
}
