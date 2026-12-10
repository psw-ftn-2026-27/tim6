using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Shared.Application.NotificationManagement;
using Shared.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Integration.NotificationManagement;

public class NotificationPreferenceManagementTests : BaseIntegrationTest
{
    private const string Url = "/api/shared/notifications/preferences";

    public NotificationPreferenceManagementTests(SharedNotificationsApiFactory factory) : base(factory) { }

    [Fact]
    public async Task First_read_returns_all_registered_types_enabled_without_creating_preferences()
    {
        using var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var preferences = await client.GetFromJsonAsync<NotificationPreferenceDto[]>(Url);

        preferences.Should().ContainSingle(item => item.Type == "payment.gift-card-received" &&
            item.Name == "Gift card received" &&
            item.Description == "Get notified when you receive a gift card." && item.Enabled);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.NotificationPreferences.Should().BeEmpty();
    }

    [Fact]
    public async Task Change_to_one_type_is_visible_on_a_later_read_for_the_same_user_only()
    {
        using var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"{Url}/payment.gift-card-received",
            new SetNotificationPreferenceDto(false));
        var own = await client.GetFromJsonAsync<NotificationPreferenceDto[]>(Url);
        using var otherClient = Factory.CreateClientFor(WellKnownUsers.SecondExplorer, "explorer");
        var other = await otherClient.GetFromJsonAsync<NotificationPreferenceDto[]>(Url);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        own.Should().ContainSingle(item => item.Type == "payment.gift-card-received" && !item.Enabled);
        other.Should().ContainSingle(item => item.Type == "payment.gift-card-received" && item.Enabled);
    }

    [Fact]
    public async Task Disable_all_disables_currently_registered_types()
    {
        using var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsync($"{Url}/disable-all", null);
        var preferences = await client.GetFromJsonAsync<NotificationPreferenceDto[]>(Url);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        preferences.Should().OnlyContain(item => !item.Enabled);
    }

    [Fact]
    public async Task Unregistered_type_is_rejected_without_changing_preferences()
    {
        using var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "explorer");

        var response = await client.PutAsJsonAsync($"{Url}/unknown.type",
            new SetNotificationPreferenceDto(false));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        await using var context = Factory.CreateContext<SharedDbContext>();
        context.NotificationPreferences.Should().BeEmpty();
    }

    [Theory]
    [InlineData("GET", "")]
    [InlineData("PUT", "/payment.gift-card-received")]
    [InlineData("PUT", "/disable-all")]
    public async Task Anonymous_user_is_rejected(string method, string path)
    {
        using var client = Factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), Url + path);
        if (path == "/payment.gift-card-received")
            request.Content = JsonContent.Create(new SetNotificationPreferenceDto(false));

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("GET", "")]
    [InlineData("PUT", "/payment.gift-card-received")]
    [InlineData("PUT", "/disable-all")]
    public async Task User_without_a_supported_role_is_rejected(string method, string path)
    {
        using var client = Factory.CreateClientFor(WellKnownUsers.Explorer, "unsupported");
        using var request = new HttpRequestMessage(new HttpMethod(method), Url + path);
        if (path == "/payment.gift-card-received")
            request.Content = JsonContent.Create(new SetNotificationPreferenceDto(false));

        var response = await client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}
