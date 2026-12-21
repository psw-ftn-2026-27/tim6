using System.Net;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Persistence;
using Shared.Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Integration.NotificationManagement;

public class NotificationManagementCommandTests : BaseIntegrationTest
{
    public NotificationManagementCommandTests(SharedNotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_marks_their_notification_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsync($"/api/shared/notifications/{NotificationSeed.OldForExplorer.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.Notifications.Single(notification => notification.Id == NotificationSeed.OldForExplorer.Id)
            .IsRead.Should().BeTrue();
    }

    [Fact]
    public async Task Explorer_marks_all_unread_notifications_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsync("/api/shared/notifications/read-all", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await using var context = Factory.CreateContext<SharedDbContext>();
        var stored = context.Notifications
            .Where(notification => notification.RecipientId == WellKnownUsers.Explorer)
            .ToList();
        stored.Should().OnlyContain(notification => notification.IsRead);
        context.Notifications.Single(notification => notification.Id == NotificationSeed.ForSecondExplorer.Id)
            .IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task Explorer_deletes_their_notification()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.Notifications.Count();

        var response = await client.DeleteAsync($"/api/shared/notifications/{NotificationSeed.OldForExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.Notifications.Count().Should().Be(countBefore - 1);
        context.Notifications.Any(notification => notification.Id == NotificationSeed.OldForExplorer.Id).Should().BeFalse();
    }

    [Fact]
    public async Task Explorer_cannot_delete_another_users_notification()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = arrangeContext.Notifications.Count();

        var response = await client.DeleteAsync($"/api/shared/notifications/{NotificationSeed.ForSecondExplorer.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.Notifications.Count().Should().Be(countBefore);
        context.Notifications.Single(notification => notification.Id == NotificationSeed.ForSecondExplorer.Id)
            .IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task Explorer_cannot_mark_another_users_notification_as_read()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsync($"/api/shared/notifications/{NotificationSeed.ForSecondExplorer.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.Notifications.Single(notification => notification.Id == NotificationSeed.ForSecondExplorer.Id)
            .IsRead.Should().BeFalse();
    }

    [Fact]
    public async Task An_already_read_notification_cannot_be_marked_again()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsync($"/api/shared/notifications/{NotificationSeed.ReadForExplorer.Id}/read", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.Notifications.Single(notification => notification.Id == NotificationSeed.ReadForExplorer.Id)
            .IsRead.Should().BeTrue();
    }
}
