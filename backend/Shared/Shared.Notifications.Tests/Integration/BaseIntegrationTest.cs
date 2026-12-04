using System.Text.Json;
using Shared.Infrastructure.Persistence;
using Shared.Notifications.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Notifications.Tests.Integration;

public sealed class SharedNotificationsApiFactory : ExplorerApiFactory;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<SharedNotificationsApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    protected readonly SharedNotificationsApiFactory Factory;

    protected BaseIntegrationTest(SharedNotificationsApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<SharedDbContext>(SharedSeed.All);
    }
}
