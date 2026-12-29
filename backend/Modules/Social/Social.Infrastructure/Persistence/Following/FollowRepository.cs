using Neo4j.Driver;
using Social.Application.Following;
using Social.Domain.Following;

namespace Social.Infrastructure.Persistence.Following;

/// <summary>
/// Follows live in the graph: a user is a <c>User</c> node with an <c>id</c>, and a follow is a
/// <c>FOLLOWS</c> relationship from the follower to the followed user, carrying <c>createdAt</c>.
/// <see cref="Add"/> and <see cref="Remove"/> only record the change; the save applies it.
/// </summary>
internal sealed class FollowRepository : IFollowRepository
{
    private readonly IDriver _graph;
    private readonly GraphOperations _graphOperations;

    public FollowRepository(IDriver graph, GraphOperations graphOperations)
    {
        _graph = graph;
        _graphOperations = graphOperations;
    }

    public async Task<Follow?> GetAsync(Guid followerId, Guid followedUserId)
    {
        var result = await _graph.ExecutableQuery("""
                MATCH (:User {id: $followerId})-[follows:FOLLOWS]->(:User {id: $followedUserId})
                RETURN follows
                """)
            .WithParameters(new { followerId = followerId.ToString(), followedUserId = followedUserId.ToString() })
            .ExecuteAsync();

        // The commands only need to know whether the follow exists and which pair it joins,
        // so the aggregate is rebuilt from the pair alone.
        return result.Result.Count == 0 ? null : new Follow(followerId, followedUserId);
    }

    public void Add(Follow follow)
    {
        _graphOperations.Record("""
            MERGE (follower:User {id: $followerId})
            MERGE (followed:User {id: $followedUserId})
            MERGE (follower)-[follows:FOLLOWS]->(followed)
            ON CREATE SET follows.createdAt = $createdAt
            """,
            new
            {
                followerId = follow.FollowerId.ToString(),
                followedUserId = follow.FollowedUserId.ToString(),
                createdAt = follow.CreatedAt
            });
    }

    public void Remove(Follow follow)
    {
        _graphOperations.Record("""
            MATCH (:User {id: $followerId})-[follows:FOLLOWS]->(:User {id: $followedUserId})
            DELETE follows
            """,
            new { followerId = follow.FollowerId.ToString(), followedUserId = follow.FollowedUserId.ToString() });
    }
}
