using Microsoft.EntityFrameworkCore;
using Social.Application.Following;
using Social.Domain.Following;

namespace Social.Infrastructure.Persistence.Following;

internal sealed class FollowReadRepository : IFollowReadRepository
{
    private readonly SocialDbContext _dbContext;

    public FollowReadRepository(SocialDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<FollowStatus> GetFollowStatusAsync(Guid userId, Guid otherUserId)
    {
        if (await _dbContext.Follows.AnyAsync(follow =>
                follow.FollowerId == userId && follow.FollowedUserId == otherUserId))
        {
            return FollowStatus.Following;
        }

        var hasPendingRequest = await _dbContext.FollowRequests.AnyAsync(request =>
            request.SenderId == userId
            && request.RecipientId == otherUserId
            && request.Status == FollowRequestStatus.Pending);

        return hasPendingRequest ? FollowStatus.Pending : FollowStatus.Follow;
    }

    public async Task<Dictionary<Guid, FollowStatus>> GetFollowStatusesAsync(Guid userId, List<Guid> otherUserIds)
    {
        var relations = await _dbContext.Follows
            .Where(follow => follow.FollowerId == userId && otherUserIds.Contains(follow.FollowedUserId))
            .Select(follow => new { UserId = follow.FollowedUserId, Status = FollowStatus.Following })
            .Concat(_dbContext.FollowRequests
                .Where(request => request.SenderId == userId
                    && request.Status == FollowRequestStatus.Pending
                    && otherUserIds.Contains(request.RecipientId))
                .Select(request => new { UserId = request.RecipientId, Status = FollowStatus.Pending }))
            .ToListAsync();

        var statuses = otherUserIds.Distinct().ToDictionary(otherUserId => otherUserId, _ => FollowStatus.Follow);
        foreach (var relation in relations.Where(relation => relation.Status == FollowStatus.Pending))
        {
            statuses[relation.UserId] = FollowStatus.Pending;
        }

        // Written after Pending, so Following wins when both exist for the same user.
        foreach (var relation in relations.Where(relation => relation.Status == FollowStatus.Following))
        {
            statuses[relation.UserId] = FollowStatus.Following;
        }

        return statuses;
    }

    public Task<List<SentFollowRequestDto>> GetSentRequestsAsync(Guid senderId)
    {
        return _dbContext.FollowRequests
            .Where(request => request.SenderId == senderId && request.Status == FollowRequestStatus.Pending)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new SentFollowRequestDto(request.Id, request.RecipientId, request.CreatedAt, null))
            .ToListAsync();
    }

    public Task<List<FollowedUserDto>> GetFollowedUsersAsync(Guid followerId)
    {
        return _dbContext.Follows
            .Where(follow => follow.FollowerId == followerId)
            .Select(follow => new FollowedUserDto(follow.FollowedUserId, null))
            .ToListAsync();
    }

    public Task<List<ReceivedFollowRequestDto>> GetReceivedRequestsAsync(Guid recipientId)
    {
        return _dbContext.FollowRequests
            .Where(request => request.RecipientId == recipientId && request.Status == FollowRequestStatus.Pending)
            .OrderByDescending(request => request.CreatedAt)
            .Select(request => new ReceivedFollowRequestDto(request.Id, request.SenderId, request.CreatedAt, null))
            .ToListAsync();
    }

    public Task<List<FollowerDto>> GetFollowersAsync(Guid followedUserId)
    {
        return _dbContext.Follows
            .Where(follow => follow.FollowedUserId == followedUserId)
            .Select(follow => new FollowerDto(
                follow.FollowerId,
                _dbContext.Follows.Any(other =>
                    other.FollowerId == followedUserId && other.FollowedUserId == follow.FollowerId),
                null))
            .ToListAsync();
    }
}
