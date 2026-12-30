using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Application.NotificationReading;
using Shared.Domain;
using Shared.Domain.Notifications;
using Shared.Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Integration.NotificationReading;

public class NotificationReadingQueryTests : BaseIntegrationTest
{
    public NotificationReadingQueryTests(SharedNotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Explorer_sees_only_the_requested_page_of_their_notifications()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var page = await client.GetFromJsonAsync<PageResult<NotificationDto>>(
            "/api/shared/notifications?page=1&pageSize=2", JsonOptions);

        page.Should().NotBeNull();
        page.TotalCount.Should().Be(SharedSeed.All.OfType<Notification>()
            .Count(notification => notification.RecipientId == WellKnownUsers.Explorer));
        var expected = SharedSeed.All.OfType<Notification>()
            .Where(notification => notification.RecipientId == WellKnownUsers.Explorer)
            // Postgres stores CreatedAt in microseconds, so notifications seeded within the same microsecond are ordered by Id.
            .OrderByDescending(notification => notification.CreatedAt.Ticks / TimeSpan.TicksPerMicrosecond)
            .ThenByDescending(notification => notification.Id.ToString("N"), StringComparer.Ordinal)
            .Take(2).Select(notification => notification.Id);
        page.Items.Select(item => item.Id).Should().Equal(expected);
    }

    [Fact]
    public async Task A_page_past_the_last_one_has_no_notifications_but_keeps_the_total_count_of_the_explorer()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
        var expectedCount = SharedSeed.All.OfType<Notification>()
            .Count(notification => notification.RecipientId == WellKnownUsers.Explorer);

        var page = await client.GetFromJsonAsync<PageResult<NotificationDto>>(
            $"/api/shared/notifications?page={expectedCount + 1}&pageSize=1", JsonOptions);

        page.Should().NotBeNull();
        page.Items.Should().BeEmpty();
        page.TotalCount.Should().Be(expectedCount);
    }
    
    [Fact]
    public async Task Explorer_sees_their_unread_count_across_the_whole_history()
    {
        var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");
    
        var count = await client.GetFromJsonAsync<int>("/api/shared/notifications/unread-count", JsonOptions);

        count.Should().Be(SharedSeed.All.OfType<Notification>()
            .Count(notification => notification.RecipientId == WellKnownUsers.Explorer && !notification.IsRead));
    }

    [Fact]
    public async Task Anonymous_user_cannot_read_notifications()
    {
        var response = await Factory.CreateClient().GetAsync("/api/shared/notifications");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
