using System.Net;
using System.Net.WebSockets;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.Application.NotificationSending;
using Shared.Contracts.Notifications;
using Shared.Infrastructure.Persistence;
using Shared.Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Integration.NotificationSending;

public class NotificationDeliveryTests : BaseIntegrationTest
{
    private const string HubPath = "/hubs/shared/notifications";
    private const char RecordSeparator = '\u001e';
    private static readonly SendNotificationDto GiftNotification = new(WellKnownUsers.SecondExplorer,
        "payment.gift-card-received", "Gift received", "You received a new gift card.", NotificationSeed.GiftCardId);

    public NotificationDeliveryTests(SharedNotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task Recipient_receives_the_saved_notification_on_every_connection()
    {
        using var first = await ConnectAsync(GiftNotification.RecipientId);
        using var second = await ConnectAsync(GiftNotification.RecipientId);
        using var scope = Factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationApi>();

        await notifications.SendAsync(GiftNotification);

        await using var context = Factory.CreateContext<SharedDbContext>();
        var stored = await context.Notifications.SingleAsync(notification => notification.Title == GiftNotification.Title);
        var expected = new NotificationCreatedDto(stored.Id, stored.Type, stored.Title, stored.Text, stored.EntityId);
        (await ReadNotificationAsync(first)).Should().Be(expected);
        (await ReadNotificationAsync(second)).Should().Be(expected);
    }

    [Fact]
    public async Task Another_user_does_not_receive_the_notification()
    {
        using var outsider = await ConnectAsync(WellKnownUsers.Explorer);
        using var scope = Factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationApi>();

        await notifications.SendAsync(GiftNotification);

        await ExpectHubCompletionAsync(outsider);
    }

    [Fact]
    public async Task Disabled_type_is_neither_stored_nor_delivered()
    {
        using var client = Factory.CreateClientFor(GiftNotification.RecipientId, "explorer");
        var preferenceResponse = await client.PutAsJsonAsync(
            "/api/shared/notifications/preferences/payment.gift-card-received", new { enabled = false });
        preferenceResponse.EnsureSuccessStatusCode();
        using var socket = await ConnectAsync(GiftNotification.RecipientId);
        using var scope = Factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationApi>();
        await using var arrangeContext = Factory.CreateContext<SharedDbContext>();
        var countBefore = await arrangeContext.Notifications.CountAsync();

        await notifications.SendAsync(GiftNotification);

        await using var context = Factory.CreateContext<SharedDbContext>();
        (await context.Notifications.CountAsync()).Should().Be(countBefore);
        await ExpectHubCompletionAsync(socket);
    }

    [Fact]
    public async Task Reenabled_type_is_stored_and_delivered_again()
    {
        using var client = Factory.CreateClientFor(GiftNotification.RecipientId, "explorer");
        var url = "/api/shared/notifications/preferences/payment.gift-card-received";
        (await client.PutAsJsonAsync(url, new { enabled = false })).EnsureSuccessStatusCode();
        (await client.PutAsJsonAsync(url, new { enabled = true })).EnsureSuccessStatusCode();
        using var socket = await ConnectAsync(GiftNotification.RecipientId);
        using var scope = Factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationApi>();

        await notifications.SendAsync(GiftNotification);

        await using var context = Factory.CreateContext<SharedDbContext>();
        var stored = await context.Notifications.SingleAsync(notification => notification.Title == GiftNotification.Title);
        stored.RecipientId.Should().Be(GiftNotification.RecipientId);
        var expected = new NotificationCreatedDto(stored.Id, stored.Type, stored.Title, stored.Text, stored.EntityId);
        (await ReadNotificationAsync(socket)).Should().Be(expected);
    }

    [Fact]
    public async Task A_notification_that_cannot_be_saved_is_not_delivered()
    {
        using var socket = await ConnectAsync(GiftNotification.RecipientId);
        using var scope = Factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationApi>();
        var oversized = GiftNotification with { Title = new string('a', 201) };
        Func<Task> send = () => notifications.SendAsync(oversized);

        await send.Should().ThrowAsync<DbUpdateException>();

        await ExpectHubCompletionAsync(socket);
    }

    [Fact]
    public async Task A_disconnected_recipient_keeps_the_notification_without_a_replayed_event()
    {
        using var disconnected = await ConnectAsync(GiftNotification.RecipientId);
        await disconnected.CloseAsync(WebSocketCloseStatus.NormalClosure, "Leaving", CancellationToken.None);
        using var scope = Factory.Services.CreateScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationApi>();

        await notifications.SendAsync(GiftNotification);

        await using var context = Factory.CreateContext<SharedDbContext>();
        (await context.Notifications.CountAsync(notification => notification.Title == GiftNotification.Title))
            .Should().Be(1);
        using var reconnected = await ConnectAsync(GiftNotification.RecipientId);
        await ExpectHubCompletionAsync(reconnected);
    }

    [Fact]
    public async Task Anonymous_user_cannot_connect_to_receive_notifications()
    {
        using var client = Factory.CreateClient();

        using var response = await client.PostAsync($"{HubPath}/negotiate", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task User_without_an_application_role_cannot_connect_to_receive_notifications()
    {
        using var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "unsupported");

        using var response = await client.PostAsync($"{HubPath}/negotiate", null);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<WebSocket> ConnectAsync(Guid userId)
    {
        var token = Factory.CreateAccessToken(userId, "explorer");
        var client = Factory.Server.CreateWebSocketClient();
        var socket = await client.ConnectAsync(new Uri(
            $"ws://localhost{HubPath}?access_token={Uri.EscapeDataString(token)}"), CancellationToken.None);
        await SendAsync(socket, """{"protocol":"json","version":1}""");
        (await ReceiveAsync(socket)).Should().Be("{}");
        await ExpectHubCompletionAsync(socket);
        return socket;
    }

    private static async Task ExpectHubCompletionAsync(WebSocket socket)
    {
        // The receive-only hub returns a completion for an unknown method after any queued notification.
        await SendAsync(socket, """{"type":1,"invocationId":"sync","target":"Sync","arguments":[]}""");
        using var completion = JsonDocument.Parse(await ReceiveAsync(socket));
        completion.RootElement.GetProperty("type").GetInt32().Should().Be(3);
        completion.RootElement.GetProperty("invocationId").GetString().Should().Be("sync");
    }

    private static async Task<NotificationCreatedDto?> ReadNotificationAsync(WebSocket socket)
    {
        using var message = JsonDocument.Parse(await ReceiveAsync(socket));
        message.RootElement.GetProperty("target").GetString().Should().Be("NotificationCreated");
        return message.RootElement.GetProperty("arguments")[0].Deserialize<NotificationCreatedDto>(JsonOptions);
    }

    private static Task SendAsync(WebSocket socket, string message)
    {
        var payload = Encoding.UTF8.GetBytes(message + RecordSeparator);
        return socket.SendAsync(payload, WebSocketMessageType.Text, true, CancellationToken.None);
    }

    private static async Task<string> ReceiveAsync(WebSocket socket)
    {
        var buffer = new byte[4096];
        using var stream = new MemoryStream();
        WebSocketReceiveResult result;
        do
        {
            result = await socket.ReceiveAsync(buffer, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5));
            stream.Write(buffer, 0, result.Count);
        }
        while (!result.EndOfMessage);

        return Encoding.UTF8.GetString(stream.ToArray()).TrimEnd(RecordSeparator);
    }
}
