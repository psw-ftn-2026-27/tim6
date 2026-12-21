using System.Text.Json;
using Shared.Emails.Tests.Integration.Seeds;
using Shared.Infrastructure.Persistence;
using Shared.Tests;
using Xunit;

namespace Shared.Emails.Tests.Integration;

public sealed class SharedEmailsApiFactory : ExplorerApiFactory;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<SharedEmailsApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    protected readonly SharedEmailsApiFactory Factory;

    protected BaseIntegrationTest(SharedEmailsApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<SharedDbContext>(SharedSeed.All);
    }
}
