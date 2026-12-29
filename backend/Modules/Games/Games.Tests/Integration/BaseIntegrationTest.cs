using System.Text.Json;
using System.Text.Json.Serialization;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Shared.Contracts.Jobs;
using Shared.Contracts.Notifications;
using Shared.Tests;
using Xunit;

namespace Games.Tests.Integration;

// Replaces the job scheduler and the notifications with ones that remember the calls, so tests can
// check the deadline jobs of game plans and waiting rooms and the notifications of formed groups (see
// RecordingJobScheduler and RecordingNotificationApi).
public sealed class GamesApiFactory : ExplorerApiFactory
{
    public RecordingJobScheduler Jobs { get; } = new();
    public RecordingNotificationApi Notifications { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IJobScheduler>();
            services.AddSingleton<IJobScheduler>(Jobs);
            services.RemoveAll<INotificationApi>();
            services.AddSingleton<INotificationApi>(Notifications);
        });
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<GamesApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly GamesApiFactory Factory;

    protected BaseIntegrationTest(GamesApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<GamesDbContext>(GamesSeed.All);
        Factory.Jobs.Clear();
        Factory.Notifications.Clear();
    }
}
