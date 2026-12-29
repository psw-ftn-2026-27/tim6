using Social.Application.AudienceMembership;

namespace Social.Application.Audiences;

public interface IAudienceMembershipReadRepository
{
    Task<List<MyAudienceDto>> GetActiveByTouristAsync(Guid touristId);

    /// <summary>
    /// The given users who are active members of the user's audience, or whose audience the user is
    /// an active member of.
    /// </summary>
    Task<List<Guid>> GetUserIdsInSharedAudienceAsync(Guid userId, List<Guid> otherUserIds);
}
