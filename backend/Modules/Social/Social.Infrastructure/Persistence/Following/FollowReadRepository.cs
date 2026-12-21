using Microsoft.EntityFrameworkCore;
using Neo4j.Driver;
using Social.Application.Following;
using Social.Domain.Following;

namespace Social.Infrastructure.Persistence.Following;

/// <summary>
/// Reads follows from the graph and pending requests from PostgreSQL; a read that needs both
/// combines them in memory.
/// </summary>
internal sealed class FollowReadRepository : IFollowReadRepository
{
    private readonly SocialDbContext _dbContext;
    private readonly IDriver _graph;

    public FollowReadRepository(SocialDbContext dbContext, IDriver graph)
    {
        _dbContext = dbContext;
        _graph = graph;
    }

    public async Task<FollowStatus> GetFollowStatusAsync(Guid userId, Guid otherUserId)
    {
        var follows = await _graph.ExecutableQuery("""
                MATCH (:User {id: $userId})-[follows:FOLLOWS]->(:User {id: $otherUserId})
                RETURN follows
                """)
            .WithParameters(new { userId = userId.ToString(), otherUserId = otherUserId.ToString() })
            .ExecuteAsync();

        if (follows.Result.Count > 0)
        {
            return FollowStatus.Following;
        }

        var hasPendingRequest = await _dbContext.FollowRequests.AnyAsync(request =>
            request.SenderId == userId && request.RecipientId == otherUserId);

        return hasPendingRequest ? FollowStatus.Pending : FollowStatus.Follow;
    }

    public async Task<Dictionary<Guid, FollowStatus>> GetFollowStatusesAsync(Guid userId, List<Guid> otherUserIds)
    {
        var followed = await _graph.ExecutableQuery("""
                MATCH (:User {id: $userId})-[:FOLLOWS]->(followed:User)
                WHERE followed.id IN $otherUserIds
                RETURN followed.id AS id
                """)
            .WithParameters(new
            {
                userId = userId.ToString(),
                otherUserIds = otherUserIds.Select(otherUserId => otherUserId.ToString()).ToList()
            })
            .ExecuteAsync();

        var pendingRecipientIds = await _dbContext.FollowRequests
            .Where(request => request.SenderId == userId && otherUserIds.Contains(request.RecipientId))
            .Select(request => request.RecipientId)
            .ToListAsync();

        var statuses = otherUserIds.Distinct().ToDictionary(otherUserId => otherUserId, _ => FollowStatus.Follow);
        foreach (var recipientId in pendingRecipientIds)
        {
            statuses[recipientId] = FollowStatus.Pending;
        }

        // Written after Pending, so Following wins when both exist for the same user.
        foreach (var record in followed.Result)
        {
            statuses[Guid.Parse(record["id"].As<string>())] = FollowStatus.Following;
        }

        return statuses;
    }

    public Task<List<SentFollowRequestDto>> GetSentRequestsAsync(Guid senderId)
    {
        return _dbContext.FollowRequests
            .Where(request => request.SenderId == senderId)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new SentFollowRequestDto(request.Id, request.RecipientId, request.CreatedAt, null))
            .ToListAsync();
    }

    public async Task<List<FollowedUserDto>> GetFollowedUsersAsync(Guid followerId)
    {
        var followed = await _graph.ExecutableQuery("""
                MATCH (:User {id: $followerId})-[:FOLLOWS]->(followed:User)
                RETURN followed.id AS id
                """)
            .WithParameters(new { followerId = followerId.ToString() })
            .ExecuteAsync();

        return followed.Result
            .Select(record => new FollowedUserDto(Guid.Parse(record["id"].As<string>()), null))
            .ToList();
    }

    public Task<List<ReceivedFollowRequestDto>> GetReceivedRequestsAsync(Guid recipientId)
    {
        return _dbContext.FollowRequests
            .Where(request => request.RecipientId == recipientId)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new ReceivedFollowRequestDto(request.Id, request.SenderId, request.CreatedAt, null))
            .ToListAsync();
    }

    public async Task<List<FollowerDto>> GetFollowersAsync(Guid followedUserId)
    {
        var followers = await _graph.ExecutableQuery("""
                MATCH (follower:User)-[:FOLLOWS]->(user:User {id: $followedUserId})
                RETURN follower.id AS id, EXISTS { (user)-[:FOLLOWS]->(follower) } AS isFollowedBack
                """)
            .WithParameters(new { followedUserId = followedUserId.ToString() })
            .ExecuteAsync();

        return followers.Result
            .Select(record => new FollowerDto(
                Guid.Parse(record["id"].As<string>()),
                record["isFollowedBack"].As<bool>(),
                null))
            .ToList();
    }
}
