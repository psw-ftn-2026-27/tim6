using System.Text.Json;
using System.Text.Json.Serialization;
using Exploration.Infrastructure.Persistence;
using Games.Infrastructure.Persistence;
using Neo4j.Driver;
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
        Factory.ReseedGraph(SeedFollowsAsync);
        Factory.Reseed<ExplorationDbContext>([.. TourSeed.All, .. TourExecutionSeed.All]);
        Factory.Reseed<PaymentDbContext>(PurchaseTokenSeed.All);
        Factory.Reseed<GamesDbContext>([.. LocationChallengeSeed.All, .. ChallengeProgressSeed.All]);
    }

    private static Task SeedFollowsAsync(IDriver graph)
    {
        return graph.ExecutableQuery("""
                UNWIND $follows AS follow
                MERGE (follower:User {id: follow.followerId})
                MERGE (followed:User {id: follow.followedUserId})
                CREATE (follower)-[:FOLLOWS {createdAt: follow.createdAt}]->(followed)
                """)
            .WithParameters(new
            {
                follows = FollowSeed.All.Select(follow => new Dictionary<string, object>
                {
                    ["followerId"] = follow.FollowerId.ToString(),
                    ["followedUserId"] = follow.FollowedUserId.ToString(),
                    ["createdAt"] = follow.CreatedAt
                }).ToList()
            })
            .ExecuteAsync();
    }
}
