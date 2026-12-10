using System.Text.Json;
using System.Text.Json.Serialization;
using Exploration.Infrastructure.Persistence;
using Games.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence;
using Shared.Tests;
using Social.Infrastructure.Persistence;
using Social.Tests.Integration.Seeds;
using Xunit;

namespace Social.Tests.Integration;

public sealed class SocialApiFactory : ExplorerApiFactory;

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<SocialApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly SocialApiFactory Factory;

    protected BaseIntegrationTest(SocialApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<SocialDbContext>(SocialSeed.All);
        Factory.Reseed<ExplorationDbContext>([.. TourSeed.All, .. TourExecutionSeed.All]);
        Factory.Reseed<PaymentDbContext>(PurchaseTokenSeed.All);
        Factory.Reseed<GamesDbContext>([.. LocationChallengeSeed.All, .. ChallengeProgressSeed.All]);
    }
}
